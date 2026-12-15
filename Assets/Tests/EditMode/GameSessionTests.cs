using NUnit.Framework;

namespace LanternHollow.Tests
{
    public class GameSessionTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void NewSession_PhaseIntro_ElapsedZero_Patience120_Wait_CleanStep()
        {
            var session = new GameSession();

            Assert.AreEqual(GamePhase.Intro, session.Phase);
            Assert.AreEqual(0f, session.Elapsed, Tolerance);
            Assert.AreEqual(120f, session.Patience, Tolerance);
            Assert.AreEqual(CustomerAction.Wait, session.CustomerAction);
            Assert.AreEqual(RestorationStep.Clean, session.Job.Step);
        }

        [Test]
        public void BeforeStart_TickDoesNothing_ApplyToolReturnsFalse_NoMistake()
        {
            var session = new GameSession();

            session.Tick(10f);

            Assert.AreEqual(GamePhase.Intro, session.Phase);
            Assert.AreEqual(0f, session.Elapsed, Tolerance);
            Assert.AreEqual(120f, session.Patience, Tolerance);

            bool result = session.ApplyTool(Tool.Sponge, Target.Dust);

            Assert.IsFalse(result);
            Assert.AreEqual(0, session.Job.Mistakes);
        }

        [Test]
        public void StartThenTickTen_PhasePlaying_ElapsedTen_Patience110_Wait()
        {
            var session = new GameSession();

            session.Start();
            session.Tick(10f);

            Assert.AreEqual(GamePhase.Playing, session.Phase);
            Assert.AreEqual(10f, session.Elapsed, Tolerance);
            Assert.AreEqual(110f, session.Patience, Tolerance);
            Assert.AreEqual(CustomerAction.Wait, session.CustomerAction);
        }

        [Test]
        public void StartThenTwoMistakesAndTickTen_ElapsedTen_Mistakes2_Patience80_Impatient()
        {
            var session = new GameSession();

            session.Start();
            session.ApplyTool(Tool.Sponge, Target.Crack);
            session.ApplyTool(Tool.Sponge, Target.Crack);
            session.Tick(10f);

            Assert.AreEqual(10f, session.Elapsed, Tolerance);
            Assert.AreEqual(2, session.Job.Mistakes);
            Assert.AreEqual(80f, session.Patience, Tolerance);
            Assert.AreEqual(CustomerAction.Impatient, session.CustomerAction);
        }

        [Test]
        public void StartThenTickNinetyFive_Elapsed95_Patience25_Impatient_Playing()
        {
            var session = new GameSession();

            session.Start();
            session.Tick(95f);

            Assert.AreEqual(95f, session.Elapsed, Tolerance);
            Assert.AreEqual(25f, session.Patience, Tolerance);
            Assert.AreEqual(CustomerAction.Impatient, session.CustomerAction);
            Assert.AreEqual(GamePhase.Playing, session.Phase);
        }

        [Test]
        public void StartThenTickOneTwenty_Elapsed120_Patience0_Leave_Lost()
        {
            var session = new GameSession();

            session.Start();
            session.Tick(120f);

            Assert.AreEqual(120f, session.Elapsed, Tolerance);
            Assert.AreEqual(0f, session.Patience, Tolerance);
            Assert.AreEqual(CustomerAction.Leave, session.CustomerAction);
            Assert.AreEqual(GamePhase.Lost, session.Phase);
        }

        [Test]
        public void AfterLost_TickAndApplyToolDoNothing()
        {
            var session = new GameSession();

            session.Start();
            session.Tick(120f);

            int mistakesBefore = session.Job.Mistakes;

            session.Tick(10f);

            Assert.AreEqual(120f, session.Elapsed, Tolerance);
            Assert.AreEqual(GamePhase.Lost, session.Phase);

            bool result = session.ApplyTool(Tool.Sponge, Target.Dust);

            Assert.IsFalse(result);
            Assert.AreEqual(mistakesBefore, session.Job.Mistakes);
        }

        [Test]
        public void StartThenFullCorrectSequence_NoTick_Won_Thank_ProgressOne_MistakesZero()
        {
            var session = new GameSession();

            session.Start();

            for (int i = 0; i < 5; i++)
            {
                session.ApplyTool(Tool.Sponge, Target.Dust);
            }
            for (int i = 0; i < 2; i++)
            {
                session.ApplyTool(Tool.Glue, Target.Crack);
            }
            for (int i = 0; i < 3; i++)
            {
                session.ApplyTool(Tool.Spray, Target.Scratch);
            }
            session.ApplyTool(Tool.Play, Target.Turntable);

            Assert.AreEqual(GamePhase.Won, session.Phase);
            Assert.AreEqual(CustomerAction.Thank, session.CustomerAction);
            Assert.AreEqual(1f, session.Job.Progress, Tolerance);
            Assert.AreEqual(0, session.Job.Mistakes);

            session.Tick(10f);

            Assert.AreEqual(0f, session.Elapsed, Tolerance);
            Assert.AreEqual(GamePhase.Won, session.Phase);
        }

        [Test]
        public void StartThenTickSixtyThenFullSequence_Won_Thank_Patience60()
        {
            var session = new GameSession();

            session.Start();
            session.Tick(60f);

            for (int i = 0; i < 5; i++)
            {
                session.ApplyTool(Tool.Sponge, Target.Dust);
            }
            for (int i = 0; i < 2; i++)
            {
                session.ApplyTool(Tool.Glue, Target.Crack);
            }
            for (int i = 0; i < 3; i++)
            {
                session.ApplyTool(Tool.Spray, Target.Scratch);
            }
            session.ApplyTool(Tool.Play, Target.Turntable);

            Assert.AreEqual(GamePhase.Won, session.Phase);
            Assert.AreEqual(CustomerAction.Thank, session.CustomerAction);
            Assert.AreEqual(60f, session.Patience, Tolerance);
        }

        [Test]
        public void AfterLost_StartKeepsLost()
        {
            var session = new GameSession();

            session.Start();
            session.Tick(120f);
            session.Start();

            Assert.AreEqual(GamePhase.Lost, session.Phase);
        }

        [Test]
        public void RestartFromActiveState_ResetsToIntro()
        {
            var session = new GameSession();

            session.Start();
            session.Tick(30f);
            session.ApplyTool(Tool.Sponge, Target.Crack);
            session.ApplyTool(Tool.Sponge, Target.Crack);

            Assert.AreEqual(2, session.Job.Mistakes);

            session.Restart();

            Assert.AreEqual(GamePhase.Intro, session.Phase);
            Assert.AreEqual(0f, session.Elapsed, Tolerance);
            Assert.AreEqual(120f, session.Patience, Tolerance);
            Assert.AreEqual(CustomerAction.Wait, session.CustomerAction);
            Assert.AreEqual(RestorationStep.Clean, session.Job.Step);
            Assert.AreEqual(0, session.Job.Mistakes);
            Assert.AreEqual(0f, session.Job.Progress, Tolerance);
        }

        [Test]
        public void RestartFromLost_ResetsToIntro()
        {
            var session = new GameSession();

            session.Start();
            session.Tick(120f);

            Assert.AreEqual(GamePhase.Lost, session.Phase);

            session.Restart();

            Assert.AreEqual(GamePhase.Intro, session.Phase);

            session.Start();
            session.Tick(10f);

            Assert.AreEqual(GamePhase.Playing, session.Phase);
            Assert.AreEqual(110f, session.Patience, Tolerance);
            Assert.AreEqual(CustomerAction.Wait, session.CustomerAction);
        }

        [Test]
        public void RestartFromWon_ResetsToIntro()
        {
            var session = new GameSession();

            session.Start();

            for (int i = 0; i < 5; i++)
            {
                session.ApplyTool(Tool.Sponge, Target.Dust);
            }
            for (int i = 0; i < 2; i++)
            {
                session.ApplyTool(Tool.Glue, Target.Crack);
            }
            for (int i = 0; i < 3; i++)
            {
                session.ApplyTool(Tool.Spray, Target.Scratch);
            }
            session.ApplyTool(Tool.Play, Target.Turntable);

            Assert.AreEqual(GamePhase.Won, session.Phase);

            session.Restart();

            Assert.AreEqual(GamePhase.Intro, session.Phase);
            Assert.AreEqual(RestorationStep.Clean, session.Job.Step);
        }

        [Test]
        public void RestartInIntro_StaysUnchanged()
        {
            var session = new GameSession();

            session.Restart();

            Assert.AreEqual(GamePhase.Intro, session.Phase);
            Assert.AreEqual(0f, session.Elapsed, Tolerance);
            Assert.AreEqual(120f, session.Patience, Tolerance);
            Assert.AreEqual(CustomerAction.Wait, session.CustomerAction);
            Assert.AreEqual(RestorationStep.Clean, session.Job.Step);
        }
    }
}
