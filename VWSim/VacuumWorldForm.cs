using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

using VWSim.Core;

namespace VWSim
{
    public partial class VacuumWorldForm : Form
    {
        private AgentSimulation _randomAgentSimulation;
        private AgentSimulation _simpleReflexAgentSimulation;
        private AgentSimulation _modelBasedReflexAgentSimulation;

        private VacuumSimulation _simulations;

        private VacuumWorldRenderer _renderer;

        private System.Windows.Forms.Timer _cleaningTimer;
        private int _animationStep = 0;


        private CancellationTokenSource _cancellationTokenSource;

        private VacuumGrid _vacuumGrid;

        private int PICTUREBOX_SIZE;
        private int GRID_SIZE;
        private int CELL_SIZE;

        private const int DEFAULT_DELAY_MS = 300; // Default delay, can be changed at runtime via TrackBar
        private const int MAX_SIMULATION_STEPS = 50; // Maximum number of steps for each agent simulation

        private int _simulationDelayMs = DEFAULT_DELAY_MS;

        public VacuumWorldForm()
        {
            InitializeComponent();

            InitComboBoxGridSizesSelection();
            GetVacuumWorldDimensions();
            InitRenderer();
            InitAgentSimulationPanelRenderers();
            InitAgentLabelName();
            InitCancelButton();
            InitLabelStatus();
            InitCleaningTimer();
        }

        private void InitComboBoxGridSizesSelection()
        {
            if (comboBoxGridSizes.Items.Count > 0)
            {
                comboBoxGridSizes.SelectedIndex = 0; // Default to 2x2 grid size
            }
        }

        private void GetVacuumWorldDimensions()
        {
            PICTUREBOX_SIZE = agentSimulationPanelRandom.GetVacuumWorldPictureBox().Width;
            GRID_SIZE = GetSelectedGridSize(comboBoxGridSizes.SelectedItem.ToString());
            CELL_SIZE = PICTUREBOX_SIZE / GRID_SIZE;
        }

        private void InitRenderer()
        {
            Debug.WriteLine($"Checking if VacuumGrid is initialized before the renderer is created: {_vacuumGrid != null}");

            _renderer = new VacuumWorldRenderer(PICTUREBOX_SIZE, CELL_SIZE, GRID_SIZE);
        }

        private void InitAgentSimulationPanelRenderers()
        {
            agentSimulationPanelRandom.Renderer = _renderer;
            agentSimulationPanelSFA.Renderer = _renderer;
            agentSimulationPanelMBRA.Renderer = _renderer;
        }

        private void InitLabelStatus()
        {
            labelStatus.Text = "Click SIMULATE to start cleaning.";
        }

        private void InitCancelButton()
        {
            ButtonUtil.SetButtonState(buttonCancel, false); // Disable the Cancel button initially
        }

        private void InitSimulations()
        {
            VacuumWorldGenerator generator = new VacuumWorldGenerator();
            VacuumWorldState initialState = generator.Generate(_vacuumGrid);

            VacuumEnvironment randomAgentEnv = new VacuumEnvironment(initialState, _vacuumGrid);
            VacuumEnvironment simpleReflexAgentEnv = new VacuumEnvironment(initialState, _vacuumGrid);
            VacuumEnvironment modelBasedReflexAgentEnv = new VacuumEnvironment(initialState, _vacuumGrid);

            RandomAgent randomAgent = new RandomAgent();
            SimpleReflexAgent simpleReflexAgent = new SimpleReflexAgent();
            ModelBasedReflexAgent modelBasedReflexAgent = new ModelBasedReflexAgent();

            _randomAgentSimulation = new AgentSimulation(randomAgentEnv, randomAgent, "Random Agent");
            _simpleReflexAgentSimulation = new AgentSimulation(simpleReflexAgentEnv, simpleReflexAgent, "Simple Reflex Agent");
            _modelBasedReflexAgentSimulation = new AgentSimulation(modelBasedReflexAgentEnv, modelBasedReflexAgent, "Model-Based Reflex Agent");

            _simulations = new VacuumSimulation(
                            new List<AgentSimulation> {
                                _randomAgentSimulation,
                                _simpleReflexAgentSimulation,
                                _modelBasedReflexAgentSimulation
                            });
        }

        private void InitAgentLabelName()
        {
            agentSimulationPanelRandom.RenderAgentName("Random Agent");
            agentSimulationPanelSFA.RenderAgentName("Simple Reflex Agent");
            agentSimulationPanelMBRA.RenderAgentName("Model-Based Reflex Agent");
        }

        private void InitAgentSimulationPanels()
        {
            agentSimulationPanelRandom.Initialize(_randomAgentSimulation);
            agentSimulationPanelSFA.Initialize(_simpleReflexAgentSimulation);
            agentSimulationPanelMBRA.Initialize(_modelBasedReflexAgentSimulation);
        }

        private void ShowFinalResults(AgentSimulationPanel agentSimulationPanel, AgentSimulation agentSimulation)
        {
            int finalScore = agentSimulation.Agent.Performance;
            int cleanedDirts = agentSimulation.Environment.TotalCleanedCount;
            int totalDirts = agentSimulation.Environment.TotalDirtCount;

            string finalScoreMessage = $"FINAL SCORE: {finalScore}\n\n";

            string agentReport = agentSimulation.Agent.GetFinalReport(cleanedDirts, totalDirts);

            agentSimulationPanel.Log(finalScoreMessage + agentReport);
        }

        private void ShowDoneCleaningLabel()
        {
            labelStatus.Text = "DONE.";
        }

        private void InitCleaningTimer()
        {
            _cleaningTimer = new System.Windows.Forms.Timer();
            _cleaningTimer.Interval = 500; // How fast the "Cleaning..." animation updates (in milliseconds)

            _cleaningTimer.Tick += (s, e) =>
            {
                _animationStep++;
                labelStatus.Text = "Cleaning" + new string('.', (_animationStep % 3) + 1);
            };
        }

        private async Task RunAgentSimulationAsync(
            AgentSimulation agentSimulation,
            AgentSimulationPanel agentSimPanel,
            CancellationToken cancellationToken,
            int maxSteps = MAX_SIMULATION_STEPS
        )
        {
            bool finishedOnOwn = false;

            for (int step = 0; step < maxSteps; step++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var percept = agentSimulation.Environment.Percept(agentSimulation.Agent);
                SimulationStepResult simResult = agentSimulation.RunStep();

                string agentThought = agentSimulation.Agent.GetThought(percept, simResult.Action);

                agentSimPanel.UpdateSimulationStep(simResult, step + 1);
                agentSimPanel.Log(agentThought);

                if (agentSimulation.Agent.AmIDoneCleaningAllDirtyCells || simResult.Action == "NoOp")
                {
                    finishedOnOwn = true;
                    agentSimPanel.RenderAgentStatusOverlay("AGENT DONE", Color.LimeGreen);
                    agentSimPanel.Log(agentSimulation.Agent.GetCompletionThought(true));
                    break;
                }

                await Task.Delay(_simulationDelayMs, cancellationToken);
            }

            if (!finishedOnOwn)
            {
                agentSimPanel.RenderAgentStatusOverlay("UNABLE TO INFER", Color.OrangeRed);
                agentSimPanel.Log(agentSimulation.Agent.GetCompletionThought(false));
            }

            agentSimPanel.PrintBreakLine();
            ShowFinalResults(agentSimPanel, agentSimulation);
        }

        private void HandleGridSizeSelection()
        {
            Debug.WriteLine($"Selected grid size: {comboBoxGridSizes.SelectedItem}");

            string selectedSize = comboBoxGridSizes.SelectedItem.ToString();
            int gridSize = GetSelectedGridSize(selectedSize);
            _vacuumGrid = new VacuumGrid(gridSize, gridSize);

            GetVacuumWorldDimensions();
            InitRenderer();
            InitAgentSimulationPanelRenderers();
        }

        private int GetSelectedGridSize(string selectedSize)
        {
            return int.Parse(selectedSize.Split('x')[0]);
        }


        // ========================= EVENT HANDLERS =========================

        private async void buttonSimulate_Click(object sender, EventArgs e)
        {
            labelStatus.Text = "Cleaning.";

            _cleaningTimer.Start();

            comboBoxGridSizes.Enabled = false; // Disable the ComboBox during simulation
            trackBarSimulationSpeed.Enabled = true; // Enable speed adjustment during simulation

            InitSimulations();
            InitAgentSimulationPanels();

            agentSimulationPanelRandom.PrintBreakLine();
            agentSimulationPanelSFA.PrintBreakLine();
            agentSimulationPanelMBRA.PrintBreakLine();

            _cancellationTokenSource = new CancellationTokenSource();

            CancellationToken cancellationToken = _cancellationTokenSource.Token;

            ButtonUtil.SetButtonState(buttonSimulate, false);
            ButtonUtil.SetButtonState(buttonCancel, true);

            await Task.Delay(_simulationDelayMs);

            try
            {
                // Launch all three tasks
                Task randomAgentTask = RunAgentSimulationAsync(_randomAgentSimulation, agentSimulationPanelRandom, cancellationToken);
                Task simpleReflexAgentTask = RunAgentSimulationAsync(_simpleReflexAgentSimulation, agentSimulationPanelSFA, cancellationToken);
                Task mbrAgentTask = RunAgentSimulationAsync(_modelBasedReflexAgentSimulation, agentSimulationPanelMBRA, cancellationToken);

                // Wait for all TASKS to complete
                await Task.WhenAll(randomAgentTask, simpleReflexAgentTask, mbrAgentTask);

                ShowDoneCleaningLabel();
            }
            catch (OperationCanceledException)
            {
                agentSimulationPanelRandom.RenderAgentStatusOverlay("CANCELLED", Color.Red);
                agentSimulationPanelSFA.RenderAgentStatusOverlay("CANCELLED", Color.Red);

                // Only show the final results for the Model-Based Reflex Agent if it hasn't finished cleaning all dirty cells
                if (!_modelBasedReflexAgentSimulation.Agent.AmIDoneCleaningAllDirtyCells)
                {
                    agentSimulationPanelMBRA.RenderAgentStatusOverlay("CANCELLED", Color.Red);
                    agentSimulationPanelMBRA.Log(_modelBasedReflexAgentSimulation.Agent.GetCancelThought());
                    agentSimulationPanelMBRA.PrintBreakLine();
                    ShowFinalResults(agentSimulationPanelMBRA, _modelBasedReflexAgentSimulation);
                }

                agentSimulationPanelRandom.Log(_randomAgentSimulation.Agent.GetCancelThought());
                agentSimulationPanelSFA.Log(_simpleReflexAgentSimulation.Agent.GetCancelThought());

                agentSimulationPanelRandom.PrintBreakLine();
                agentSimulationPanelSFA.PrintBreakLine();

                ShowFinalResults(agentSimulationPanelRandom, _randomAgentSimulation);
                ShowFinalResults(agentSimulationPanelSFA, _simpleReflexAgentSimulation);

                labelStatus.Text = "CANCELLED.";
            }
            finally
            {
                _cleaningTimer.Stop();

                ButtonUtil.SetButtonState(buttonSimulate, true);
                ButtonUtil.SetButtonState(buttonCancel, false);

                _cancellationTokenSource.Dispose();
                _cancellationTokenSource = null;

                comboBoxGridSizes.Enabled = true; // Re-enable the ComboBox after simulation
                trackBarSimulationSpeed.Enabled = false; // Disable speed adjustment when simulation ends
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            _cancellationTokenSource?.Cancel();
        }

        private void comboBoxGridSizes_SelectedIndexChanged(object sender, EventArgs e)
        {
            HandleGridSizeSelection();
        }

        private void trackBarSimulationSpeed_Scroll(object sender, EventArgs e)
        {
            _simulationDelayMs = trackBarSimulationSpeed.Value;
            labelSimulationSpeed.Text = $"Speed: {_simulationDelayMs}ms";
        }
    }

}
