namespace LanternHollow
{
    public enum CustomerAction
    {
        Wait,
        Impatient,
        Leave,
        Thank
    }

    public struct CustomerDecision
    {
        public float Patience;
        public CustomerAction Action;
    }

    public static class CustomerBrain
    {
        public static CustomerDecision Decide(float elapsedSeconds, int mistakes, float progress, CustomerAction current)
        {
            float patience = Tuning.MaxPatience
                - elapsedSeconds * Tuning.PatienceLostPerSecond
                - mistakes * Tuning.PatienceLostPerMistake;

            if (patience < 0f)
            {
                patience = 0f;
            }
            else if (patience > Tuning.MaxPatience)
            {
                patience = Tuning.MaxPatience;
            }

            if (current == CustomerAction.Leave || current == CustomerAction.Thank)
            {
                return new CustomerDecision { Patience = patience, Action = current };
            }

            if (progress >= 1f)
            {
                return new CustomerDecision { Patience = patience, Action = CustomerAction.Thank };
            }

            if (patience <= 0f)
            {
                return new CustomerDecision { Patience = patience, Action = CustomerAction.Leave };
            }

            if (patience < Tuning.ImpatientThreshold)
            {
                return new CustomerDecision { Patience = patience, Action = CustomerAction.Impatient };
            }

            return new CustomerDecision { Patience = patience, Action = CustomerAction.Wait };
        }
    }
}
