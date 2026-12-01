using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using static Existence.Tests.Fakeland;

namespace Existence.Tests
{
    /// <summary>
    /// tests the Quota element with D'Hondt, which only changes how many seats are base seats, never the result
    /// </summary>
    [TestClass]
    public class QuotaTest
    {
        private static FakeParty P(string sName, long lVotes) => new FakeParty(sName, lVotes);

        /// <summary>
        /// validates that what the quota divides changes the base seats but not the seats. 10 seats with a 10%
        /// threshold leaves 8,700 votes above it, a quota of 870 that the Liberals' 3,600 votes hold 4 times, while
        /// the 10,000 valid votes give a quota of 1,000 that they hold 3 times. Either way D'Hondt gives the Liberals 4,
        /// the Conservatives 4 and the Socialists 2. Both quotas are whole numbers, so rounding down changes nothing
        /// </summary>
        [TestMethod]
        [DataRow("PartyAboveThresholdVotes", false, 870, 4)]
        [DataRow("PartyAboveThresholdVotes", true, 870, 4)]
        [DataRow("ValidVotes", false, 1000, 3)]
        [DataRow("ValidVotes", true, 1000, 3)]
        public void ValidateDHondtQuotaOnlyChangesBaseSeats(string sDivides, bool roundDown, int iQuota, int iLiberalBaseSeats)
        {
            FakeElection e = new FakeElection
            {
                ElectoralThreshold = 10,
                Quota = (sDivides, roundDown),
                Constituencies = { new FakeConstituency("Capital", 10, P(Liberals, 3600), P(Conservatives, 3100), P(Socialists, 2000), P(Pirates, 900), P(Cheaters, 400)) },
            };
            FakeElectionResult r = FakeElection.Run(e.ToSingleDistrictXml());
            Assert.AreEqual(0, r.ExitCode, r.Error);
            Assert.AreEqual(iQuota, (decimal)r.Output.Element("Quota")!);
            Assert.AreEqual(iLiberalBaseSeats, (int)r.Party(null, Liberals).Attribute("BaseSeats")!);
            Dictionary<string, int> seats = new[] { Liberals, Conservatives, Socialists, Pirates, Cheaters }.ToDictionary(p => p, p => (int)r.Party(null, p).Attribute("Seats")!);
            CollectionAssert.AreEquivalent(new Dictionary<string, int> { [Liberals] = 4, [Conservatives] = 4, [Socialists] = 2, [Pirates] = 0, [Cheaters] = 0 }, seats);
        }

        /// <summary>
        /// validates that a rounded-down quota that gives out more base seats than there are fails: 11 votes for 4
        /// seats is a quota of 2, which the Liberals' 6 votes hold 3 times and the Conservatives' 5 twice
        /// </summary>
        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void ValidateDHondtRoundedDownQuotaCanGiveOutTooManySeats(bool roundDown)
        {
            FakeElection e = new FakeElection
            {
                Quota = ("ValidVotes", roundDown),
                Constituencies = { new FakeConstituency("Capital", 4, P(Liberals, 6), P(Conservatives, 5)) },
            };
            FakeElectionResult r = FakeElection.Run(e.ToSingleDistrictXml());
            if (roundDown)
            {
                Assert.AreEqual(1, r.ExitCode);
                StringAssert.Contains(r.Error, "the base seats add up to 5, more than the 4 there are");
            }
            else
            {
                Assert.AreEqual(0, r.ExitCode, r.Error);
                Assert.AreEqual(2, (int)r.Party(null, Liberals).Attribute("Seats")!);
                Assert.AreEqual(2, (int)r.Party(null, Conservatives).Attribute("Seats")!);
            }
        }
    }
}
