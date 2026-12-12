using NUnit.Framework;

namespace LanternHollow.Tests
{
    public class RestorationJobTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void NewJob_CleanStep_AllCountsSet_ProgressZero_MistakesZero()
        {
            var job = new RestorationJob();

            Assert.AreEqual(RestorationStep.Clean, job.Step);
            Assert.AreEqual(5, job.RemainingDust);
            Assert.AreEqual(2, job.RemainingCracks);
            Assert.AreEqual(3, job.RemainingScratches);
            Assert.AreEqual(0, job.CompletedActions);
            Assert.AreEqual(0, job.Mistakes);
            Assert.AreEqual(0f, job.Progress, Tolerance);
        }

        [Test]
        public void OneSpongeOnDust_ReturnsTrue_DustDecremented_ProgressOneOfEleven()
        {
            var job = new RestorationJob();

            bool result = job.ApplyTool(Tool.Sponge, Target.Dust);

            Assert.IsTrue(result);
            Assert.AreEqual(RestorationStep.Clean, job.Step);
            Assert.AreEqual(4, job.RemainingDust);
            Assert.AreEqual(1, job.CompletedActions);
            Assert.AreEqual(0.0909f, job.Progress, Tolerance);
            Assert.AreEqual(0, job.Mistakes);
        }

        [Test]
        public void FourSpongesOnDust_StillClean_ThenFifthAdvancesToRepair()
        {
            var job = new RestorationJob();

            for (int i = 0; i < 4; i++)
            {
                Assert.IsTrue(job.ApplyTool(Tool.Sponge, Target.Dust));
                Assert.AreEqual(RestorationStep.Clean, job.Step);
            }

            Assert.AreEqual(1, job.RemainingDust);
            Assert.AreEqual(4, job.CompletedActions);

            Assert.IsTrue(job.ApplyTool(Tool.Sponge, Target.Dust));
            Assert.AreEqual(RestorationStep.Repair, job.Step);
            Assert.AreEqual(0, job.RemainingDust);
            Assert.AreEqual(5, job.CompletedActions);
        }

        [Test]
        public void SpongeOnCrackDuringClean_ReturnsFalse_Mistake_CountsUnchanged()
        {
            var job = new RestorationJob();

            bool result = job.ApplyTool(Tool.Sponge, Target.Crack);

            Assert.IsFalse(result);
            Assert.AreEqual(1, job.Mistakes);
            Assert.AreEqual(RestorationStep.Clean, job.Step);
            Assert.AreEqual(5, job.RemainingDust);
            Assert.AreEqual(2, job.RemainingCracks);
            Assert.AreEqual(3, job.RemainingScratches);
        }

        [Test]
        public void SprayOnScratchDuringClean_ReturnsFalse_Mistake_ScratchesUnchanged()
        {
            var job = new RestorationJob();

            bool result = job.ApplyTool(Tool.Spray, Target.Scratch);

            Assert.IsFalse(result);
            Assert.AreEqual(1, job.Mistakes);
            Assert.AreEqual(RestorationStep.Clean, job.Step);
            Assert.AreEqual(3, job.RemainingScratches);
        }

        [Test]
        public void PlayOnTurntableDuringClean_ReturnsFalse_Mistake_StepStillClean()
        {
            var job = new RestorationJob();

            bool result = job.ApplyTool(Tool.Play, Target.Turntable);

            Assert.IsFalse(result);
            Assert.AreEqual(1, job.Mistakes);
            Assert.AreEqual(RestorationStep.Clean, job.Step);
        }

        [Test]
        public void FullCorrectSequence_AllTrue_StepDone_ProgressOne_MistakesZero()
        {
            var job = new RestorationJob();

            for (int i = 0; i < 5; i++)
            {
                Assert.IsTrue(job.ApplyTool(Tool.Sponge, Target.Dust), $"sponge {i}");
            }
            for (int i = 0; i < 2; i++)
            {
                Assert.IsTrue(job.ApplyTool(Tool.Glue, Target.Crack), $"glue {i}");
            }
            for (int i = 0; i < 3; i++)
            {
                Assert.IsTrue(job.ApplyTool(Tool.Spray, Target.Scratch), $"spray {i}");
            }
            Assert.IsTrue(job.ApplyTool(Tool.Play, Target.Turntable));

            Assert.AreEqual(RestorationStep.Done, job.Step);
            Assert.AreEqual(11, job.CompletedActions);
            Assert.AreEqual(1f, job.Progress, Tolerance);
            Assert.AreEqual(0, job.Mistakes);
        }

        [Test]
        public void Restart_ResetsEverything_ToInitialState()
        {
            var job = new RestorationJob();

            job.ApplyTool(Tool.Sponge, Target.Dust);
            job.ApplyTool(Tool.Sponge, Target.Dust);
            job.ApplyTool(Tool.Sponge, Target.Crack);
            job.Restart();

            Assert.AreEqual(RestorationStep.Clean, job.Step);
            Assert.AreEqual(5, job.RemainingDust);
            Assert.AreEqual(2, job.RemainingCracks);
            Assert.AreEqual(3, job.RemainingScratches);
            Assert.AreEqual(0, job.CompletedActions);
            Assert.AreEqual(0, job.Mistakes);
            Assert.AreEqual(0f, job.Progress, Tolerance);
        }

        [Test]
        public void UseAfterDone_ReturnsFalse_MistakesStayZero()
        {
            var job = new RestorationJob();

            for (int i = 0; i < 5; i++)
            {
                job.ApplyTool(Tool.Sponge, Target.Dust);
            }
            for (int i = 0; i < 2; i++)
            {
                job.ApplyTool(Tool.Glue, Target.Crack);
            }
            for (int i = 0; i < 3; i++)
            {
                job.ApplyTool(Tool.Spray, Target.Scratch);
            }
            job.ApplyTool(Tool.Play, Target.Turntable);

            bool result = job.ApplyTool(Tool.Sponge, Target.Dust);

            Assert.IsFalse(result);
            Assert.AreEqual(RestorationStep.Done, job.Step);
            Assert.AreEqual(0, job.Mistakes);
        }
    }
}