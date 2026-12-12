namespace LanternHollow
{
    public enum Tool
    {
        Sponge,
        Glue,
        Spray,
        Play
    }

    public enum Target
    {
        Dust,
        Crack,
        Scratch,
        Turntable
    }

    public enum RestorationStep
    {
        Clean,
        Repair,
        Polish,
        Test,
        Done
    }

    public class RestorationJob
    {
        private static int TotalActions =>
            Tuning.DustCount + Tuning.CrackCount + Tuning.ScratchCount + Tuning.TurntableActionCount;

        private int _remainingDust;
        private int _remainingCracks;
        private int _remainingScratches;
        private int _remainingTurntable;

        public RestorationStep Step { get; private set; }
        public int RemainingDust => _remainingDust;
        public int RemainingCracks => _remainingCracks;
        public int RemainingScratches => _remainingScratches;
        public int CompletedActions { get; private set; }
        public int Mistakes { get; private set; }
        public float Progress => (float)CompletedActions / TotalActions;

        public RestorationJob()
        {
            Restart();
        }

        public void Restart()
        {
            _remainingDust = Tuning.DustCount;
            _remainingCracks = Tuning.CrackCount;
            _remainingScratches = Tuning.ScratchCount;
            _remainingTurntable = Tuning.TurntableActionCount;
            Step = RestorationStep.Clean;
            CompletedActions = 0;
            Mistakes = 0;
        }

        public bool ApplyTool(Tool tool, Target target)
        {
            if (Step == RestorationStep.Done)
            {
                return false;
            }

            bool valid;
            switch (Step)
            {
                case RestorationStep.Clean:
                    valid = tool == Tool.Sponge && target == Target.Dust;
                    if (valid)
                    {
                        _remainingDust--;
                        CompletedActions++;
                        if (_remainingDust == 0)
                        {
                            Step = RestorationStep.Repair;
                        }
                    }
                    break;
                case RestorationStep.Repair:
                    valid = tool == Tool.Glue && target == Target.Crack;
                    if (valid)
                    {
                        _remainingCracks--;
                        CompletedActions++;
                        if (_remainingCracks == 0)
                        {
                            Step = RestorationStep.Polish;
                        }
                    }
                    break;
                case RestorationStep.Polish:
                    valid = tool == Tool.Spray && target == Target.Scratch;
                    if (valid)
                    {
                        _remainingScratches--;
                        CompletedActions++;
                        if (_remainingScratches == 0)
                        {
                            Step = RestorationStep.Test;
                        }
                    }
                    break;
                case RestorationStep.Test:
                    valid = tool == Tool.Play && target == Target.Turntable;
                    if (valid)
                    {
                        _remainingTurntable--;
                        CompletedActions++;
                        if (_remainingTurntable == 0)
                        {
                            Step = RestorationStep.Done;
                        }
                    }
                    break;
                case RestorationStep.Done:
                default:
                    valid = false;
                    break;
            }

            if (valid)
            {
                return true;
            }

            Mistakes++;
            return false;
        }
    }
}