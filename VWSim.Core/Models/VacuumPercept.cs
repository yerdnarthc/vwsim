namespace VWSim.Core.Models
{
    public class VacuumPercept
    {
        public int Row { get; }
        public int Col { get; }
        public bool IsDirty { get; }
        public bool UpBlocked { get; }
        public bool DownBlocked { get; }
        public bool LeftBlocked { get; }
        public bool RightBlocked { get; }

        public VacuumPercept(
            int row,
            int col,
            bool isDirty,
            bool upBlocked,
            bool downBlocked,
            bool leftBlocked,
            bool rightBlocked)
        {
            Row = row;
            Col = col;
            IsDirty = isDirty;
            UpBlocked = upBlocked;
            DownBlocked = downBlocked;
            LeftBlocked = leftBlocked;
            RightBlocked = rightBlocked;
        }
    }
}
