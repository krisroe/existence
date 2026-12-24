using Existence.Earth.Alphabet;
using Existence.Earth.Time;
using Existence.Time;
using System;
using System.Drawing;

namespace Existence.Earth.FieldsOfStudy.Cosmology.Astronomy
{
    public static class Astronomy
    {
        public const decimal DAYS_PER_YEAR = 365.25m;

        public class LifeAttribute : Attribute
        {
            public bool Present { get; set; }
            public LifeAttribute(bool p)
            {
                Present = p;
            }
        }

        /// <summary>
        /// The star is on the main sequence: it is fusing hydrogen into helium in its core
        /// </summary>
        public class MainSequenceAttribute : Attribute
        {
        }

        /// <summary>
        /// Whether a planet is a secret
        /// </summary>
        public class SecretAttribute : Attribute
        {
            public bool IsSecret { get; set; }
            public SecretAttribute(bool IsSecret)
            {
                this.IsSecret = IsSecret;
            }
        }

        public class PlanetTypeAttribute : Attribute
        {
            public PlanetType PlanetType { get; set; }
            public PlanetTypeAttribute(PlanetType PlanetType)
            {
                this.PlanetType = PlanetType;
            }
        }

        public class CometTypeAttribute : Attribute
        {
            public CometType CometType { get; set; }
            public CometTypeAttribute(CometType CometType)
            {
                this.CometType = CometType;
            }
        }

        public class FormedFromAttribute : Attribute
        {
            public AsteroidType AsteroidType { get; set; }
            public FormedFromAttribute(AsteroidType AsteroidType)
            {
                this.AsteroidType = AsteroidType;
            }
        }

        public class AsteroidsAttribute : Attribute
        {
            public AsteroidType[] Asteroids { get; set; }
            public AsteroidsAttribute(params AsteroidType[] Asteroids)
            {
                this.Asteroids = Asteroids;
            }
        }

        /// <summary>
        /// A body moved from one planet type to another, e.g. Pluto to dwarf planet under the IAU's 2006 definition of a planet
        /// </summary>
        public class PlanetTypeReclassifiedAttribute : Attribute
        {
            public PlanetType SourcePlanetType { get; set; }
            public PlanetType TargetPlanetType { get; set; }
            public int Year { get; set; }
            public ReclassificationVisibility Visibility { get; set; }
            public string? Explanation { get; set; }
            public PlanetTypeReclassifiedAttribute(PlanetType SourcePlanetType, PlanetType TargetPlanetType, int Year, ReclassificationVisibility Visibility, string? Explanation = null)
            {
                this.SourcePlanetType = SourcePlanetType;
                this.TargetPlanetType = TargetPlanetType;
                this.Year = Year;
                this.Visibility = Visibility;
                this.Explanation = Explanation;
            }
        }

        /// <summary>
        /// A star moved from one color type to another
        /// </summary>
        public class StarColorReclassifiedAttribute : Attribute
        {
            public StarColorType SourceStarColorType { get; set; }
            public StarColorType TargetStarColorType { get; set; }
            public int Year { get; set; }
            public ReclassificationVisibility Visibility { get; set; }
            public string? Explanation { get; set; }
            public StarColorReclassifiedAttribute(StarColorType SourceStarColorType, StarColorType TargetStarColorType, int Year, ReclassificationVisibility Visibility, string? Explanation = null)
            {
                this.SourceStarColorType = SourceStarColorType;
                this.TargetStarColorType = TargetStarColorType;
                this.Year = Year;
                this.Visibility = Visibility;
                this.Explanation = Explanation;
            }
        }

        /// <summary>
        /// How publicly known something is changed from one visibility to another
        /// </summary>
        public class VisibilityReclassifiedAttribute : Attribute
        {
            public ReclassificationVisibility SourceVisibility { get; set; }
            public ReclassificationVisibility TargetVisibility { get; set; }
            public int Year { get; set; }
            public string? Explanation { get; set; }
            public VisibilityReclassifiedAttribute(ReclassificationVisibility SourceVisibility, ReclassificationVisibility TargetVisibility, int Year, string? Explanation = null)
            {
                this.SourceVisibility = SourceVisibility;
                this.TargetVisibility = TargetVisibility;
                this.Year = Year;
                this.Explanation = Explanation;
            }
        }

        public class PerihelonDateAttribute : YearDateAttribute
        {
            public PerihelonDateAttribute(int Year, int Month, int Day) : base(Year, Month, Day)
            {
                this.Year = Year;
            }
        }

        public class OrbitalPeriodAttribute : TimePeriodAttribute
        {
            public TimeSpan OrbitalPeriod { get; set;}
            public long OrbitalPeriodInTicks { get; set; }
            public OrbitalPeriodAttribute(TimePeriods PeriodType, decimal Length) : base(PeriodType)
            {
                switch (PeriodType)
                {
                    case TimePeriods.Seconds:
                        OrbitalPeriod = TimeSpan.FromSeconds((double)Length);
                        break;
                    case TimePeriods.Minutes:
                        OrbitalPeriod = TimeSpan.FromMinutes((double)Length);
                        break;
                    case TimePeriods.Hours:
                        OrbitalPeriod = TimeSpan.FromHours((double)Length);
                        break;
                    case TimePeriods.Days:
                        OrbitalPeriod = TimeSpan.FromDays((double)Length);
                        break;
                    case TimePeriods.Years:
                        OrbitalPeriod = TimeSpan.FromDays((double)(Length * DAYS_PER_YEAR));
                        break;
                    case TimePeriods.MillionsOfYears:
                        OrbitalPeriod = TimeSpan.FromDays((double)(Length * DAYS_PER_YEAR * 1000000m));
                        break;
                    default:
                        throw new ArgumentException("Invalid PeriodType");
                }
                this.OrbitalPeriod = OrbitalPeriod;
                this.OrbitalPeriodInTicks = OrbitalPeriod.Ticks;
            }
        }

        public static class Timeline
        {
            public static class HalleysComet
            {
                [PerihelonDateAttribute(1986, 2, 9)]
                public static class v1986 { }

                [PerihelonDateAttribute(2061, 7, 28)] //estimated within ~1-2 days
                public static class v2061 { }
            }
        }


        public enum AstronomicalBodyType
        {
            BlackHole,
            Galaxy,
            SolarSystem,
            Star,
            Sun,
            Planet,
        }

        /// <summary>
        /// Each type of black hole plays a unique role in astrophysics, influencing galaxy formation, star evolution, and
        /// the structure of the universe
        /// </summary>
        public enum BlackHoleType
        {
            /// <summary>
            /// Acronym: IMBH
            /// Mass: 100-100,000 the mass of the sun
            /// Formation: Thought to form through mergers of stellar-mass black holes or from the collapse of massive star clusters
            /// Evidence: Observations of dense star clusters and gravitational wave signals suggest their existence
            /// </summary>
            IntermediateMass,

            /// <summary>
            /// Hypothetical
            /// Mass: Can range from microscopic to planetary-sized
            /// Formation: Theorized to have formed in the early universe due to high-density fluctuations
            /// Evidence: No confirmed detection, but they are a possible candidate for dark matter
            /// </summary>
            Primordial,

            /// <summary>
            /// Mass: 3-100 times the mass of the sun
            /// Formation: These black holes form when massive stars collapse at the end of their life cycle in a supernova explosion
            /// Examples: Cygnus X-1 (first confirmed)
            /// </summary>
            StellarMass,

            /// <summary>
            /// Acronym: SMBH
            /// Mass: Millions to billions of times the mass of the sun
            /// Formation: Theories include gradual accretion of matter, mergers of intermediate-mass black holes, or direct
            /// collapse of massive gas clous in the early universe
            /// Location: Found at the centers of most galaxies, including the Milky Way
            /// Example: Sagittarius A* (center of Milky Way), M87* (first directly imaged black hole)
            /// </summary>
            SuperMassive,
        }

        public enum PlanetType
        {
            Mercury,
            Venus,
            Earth,
            Mars,
            Jupiter,
            Saturn,
            [AlsoKnownAs("Uranus")]
            Ouranos,
            Uranus,
            Neptune,
            Pluto,
            PlutoCharon,
            Eris,
            Oceanus,
            Dwarf,
            Rogue,
        }

        public enum AsteroidType
        {
            Ceres,
            Pallas,
            Juno,
            Vesta,
            Theia,
        }

        public enum CometType
        {
            Halley,
        }

        /// <summary>
        /// Whether a reclassification is publicly known
        /// </summary>
        public enum ReclassificationVisibility
        {
            Public,
            Private,
            Protected,
            Secret,
        }

        public enum StarColorType
        {
            Blue,
            Orange,
            Red,
            Yellow,
        }

        public class AstronomicalBody
        {
            public AstronomicalBodyType Type;
            public AstronomicalBody(AstronomicalBodyType t)
            {
                Type = t;
            }
        }

        public class BlackHole : AstronomicalBody
        {
            public BlackHoleType BlackHoleType { get; set; }
            public BlackHole(BlackHoleType blackHoleType) : base(AstronomicalBodyType.BlackHole)
            {
                BlackHoleType = blackHoleType;
            }
        }

        public class Galaxy : AstronomicalBody
        {
            public Galaxy() : base(AstronomicalBodyType.Galaxy)
            {
            }
        }

        public class Planet : AstronomicalBody
        {
            public PlanetType PlanetType;
            public Planet(PlanetType pt) : base(AstronomicalBodyType.Planet)
            {
                PlanetType = pt;
            }
        }

        public class SolarSystem : AstronomicalBody
        {
            public SunOurs SolarSystemSun;
            public SolarSystem(SunOurs s) : base(AstronomicalBodyType.SolarSystem)
            {
                SolarSystemSun = s;
            }

            /// <summary>
            /// This process took millions of years and led to the structured solar system we see today, with the Sun at
            /// its center surrounded by planets, moons, and other celestial objects
            /// </summary>
            public static class Formation
            {
                /// <summary>
                /// Hydrogen: (H2) and Helium (He) with some heavier elements
                /// </summary>
                [Age(4567, TimePeriods.MillionsOfYears)]
                public static class SolarNebulaCollapseBegins
                {
                    public static class MassiveMolecularCloudCollapsesUnderGravityLikelyTriggeredBySupernovaOrOtherShockwave
                    {
                        public static class Elements
                        {
                            public static class Dust { }
                            public static class Hydrogen { }
                            public static class Helium { }
                        }

                        public static class CentralCoreFormsFromDensestPart { }
                    }

                    

                    public static class CollapsingSolarNebula
                    {
                        public static class DenseSpinningCore { }
                    }
                }

                /// <summary>
                /// The collapsing cloud core spins faster as it shrinks (conservation of angular momentum) and starts to flatten.
                /// Free-fall collapse of a dense molecular cloud core takes roughly 100,000 years.
                /// </summary>
                [Age(50000, TimePeriods.Years)]
                public static class CloudBeginsToFlattenAndSpinFaster
                {
                    public static class SolarNebulaSpinsFasterDueToConservationOfAngularMomentum
                    {
                        /// <summary>
                        /// A short-lived "first hydrostatic core" of molecular hydrogen forms, then collapses again once the
                        /// hydrogen molecules break apart at ~2,000 K, producing the protostar
                        /// </summary>
                        public static class CentralCoreFromDensestPart { }

                        /// <summary>
                        /// Infalling material with too much angular momentum to fall straight in lands in a flattened, rotating structure
                        /// </summary>
                        public static class FirstSignsOfAProtoplanetaryDiskAppearAsGasOrganizesIntoFlattenedRotatingStructure { }
                    }
                }

                /// <summary>
                /// Class 0 protostar: deeply embedded in its infalling envelope, which still holds most of the mass
                /// </summary>
                [Age(100000, TimePeriods.Years)]
                public static class ProtostarAndProtoplanetaryDiskForm
                {
                    /// <summary>
                    /// still collapsing onto the protostar and disk
                    /// </summary>
                    public static class SolarNebula
                    {
                        /// <summary>
                        /// No hydrogen fusion. Shines from gravitational contraction and the energy of infalling material.
                        /// Deuterium fusion starts once the core reaches ~1 million K.
                        /// Bipolar jets and outflows carry away angular momentum, letting material keep falling in.
                        /// </summary>
                        public static class CentralCoreBecomesDenserAndHotterMaking
                        {
                            public static class Protostar { }
                        }

                        /// <summary>
                        /// Rotating disk of gas (~99% by mass, mostly hydrogen and helium) and dust (~1%), tens of AU across.
                        /// Material moves inward through the disk onto the protostar, driven by turbulence and magnetic fields.
                        /// </summary>
                        public static class GasOrganizesIntoFlattenedRotatingStructureMaking
                        {
                            public static class ProtoplanetaryDisk { }
                        }
                    }
                }

                /// <summary>
                /// The oldest dated solids in the solar system, calcium-aluminum-rich inclusions (CAIs), are 4,567.3 ± 0.16 million years old
                /// (Connelly et al. 2012). Meteoriticists use them as "time zero". They condensed within ~200,000 years or less, so ages
                /// counted from the start of the collapse and ages counted from CAIs differ only slightly from ~1 million years on.
                /// </summary>
                [Age(150000, TimePeriods.Years)]
                public static class FirstSolidsCondenseInTheHotInnerDisk
                {
                    /// <summary>
                    /// Hottest near the protostar and colder outward, heated mostly by accretion in the early disk
                    /// </summary>
                    public static class ProtoplanetaryDisk
                    {
                        /// <summary>
                        /// Above ~1,500 K close to the protostar (well inside 1 AU). CAIs condense here, then some are carried
                        /// outward, which is why they turn up in carbonaceous chondrites that formed far from the Sun.
                        /// </summary>
                        public static class InnerRegion
                        {
                            public static class CalciumAluminumRichInclusions { }
                        }

                        /// <summary>
                        /// Where water ice can condense (~150–170 K). A few AU out, and moving inward over time as the disk cools.
                        /// </summary>
                        public static class SnowLine { }

                        /// <summary>
                        /// Beyond the snow line: solids include ice as well as rock, so there is more solid mass to build bodies from
                        /// </summary>
                        public static class OuterRegion { }

                        /// <summary>
                        /// Short-lived radioactive aluminum-26 (half-life ~0.72 million years) is present.
                        /// It is the main heat source that will melt the earliest planetesimals.
                        /// </summary>
                        public static class Aluminum26 { }
                    }
                }

                /// <summary>
                /// Class I protostar: most of the envelope has fallen in or been blown away, and the Sun is close to its final mass
                /// </summary>
                [Age(200000, TimePeriods.Years)]
                public static class DustGrainsGrowIntoPebbles
                {
                    /// <summary>
                    /// Still accreting from the disk, with strong outflows and magnetic activity
                    /// </summary>
                    public static class Protostar { }

                    public static class ProtoplanetaryDisk
                    {
                        /// <summary>
                        /// Micron-sized dust grains stick together into millimeter-to-centimeter "pebbles".
                        /// This takes ~10,000–100,000 years near 1 AU and longer farther out.
                        /// Growth past pebble size stalls: larger aggregates bounce or break apart when they collide.
                        /// </summary>
                        public static class Pebbles { }

                        /// <summary>
                        /// Gas orbits slightly slower than solids, so the headwind makes pebbles spiral inward ("radial drift").
                        /// At 1 AU a meter-sized body would drift into the Sun in a few hundred years: the "meter-size barrier".
                        /// Pebbles pile up where the gas pressure has a local maximum and near the snow line.
                        /// </summary>
                        public static class RadialDrift { }
                    }
                }

                /// <summary>
                /// Planetesimals form directly from pebbles instead of growing gradually through every size
                /// </summary>
                [Age(300000, TimePeriods.Years)]
                public static class FirstPlanetesimalsForm
                {
                    public static class ProtoplanetaryDisk
                    {
                        /// <summary>
                        /// Pebbles bunch into dense filaments that collapse under their own gravity into planetesimals ~10–100+ km across,
                        /// skipping the meter-size barrier (streaming instability)
                        /// </summary>
                        public static class Planetisimals { }

                        /// <summary>
                        /// The parent bodies of iron meteorites accreted within ~0.1–0.5 million years of CAIs (Kruijer et al. 2014, 2017).
                        /// Aluminum-26 heat melted them, and metal sank to form cores. Iron meteorites are fragments of those cores.
                        /// </summary>
                        public static class EarliestDifferentiatedPlanetisimals { }

                        /// <summary>
                        /// Isotopes show two separate reservoirs of material: an inner "non-carbonaceous" (NC) one, which supplied the
                        /// rocky planets, and an outer "carbonaceous" (CC) one, which supplied the carbonaceous chondrites
                        /// </summary>
                        public static class InnerAndOuterIsotopicReservoirs { }
                    }
                }

                /// <summary>
                /// Class II: the envelope is gone and the young Sun is a visible pre-main-sequence T Tauri star
                /// </summary>
                [Age(500000, TimePeriods.Years)]
                public static class SunBecomesTTauriStar
                {
                    /// <summary>
                    /// A few times the present radius and luminosity, powered by contraction (no hydrogen fusion until the zero-age
                    /// main sequence, ~40–50 million years). Spins fast, accretes disk gas along its magnetic field, and flares
                    /// in X-rays ~1,000 or more times more strongly than today.
                    /// </summary>
                    public static class TTauriStar { }

                    /// <summary>
                    /// The disk stays gas-rich for millions of years. The T Tauri wind does not sweep it away: the gas is finally
                    /// removed ~4–5 million years in, by accretion onto the Sun and by photoevaporation.
                    /// </summary>
                    public static class ProtoplanetaryDisk { }
                }

                /// <summary>
                /// The largest bodies grow fastest
                /// </summary>
                [Age(750000, TimePeriods.Years)]
                public static class RunawayAndOligarchicGrowth
                {
                    public static class ProtoplanetaryDisk
                    {
                        /// <summary>
                        /// Runaway growth: gravity lets the biggest planetesimals sweep up material faster than smaller ones.
                        /// Oligarchic growth: each large body then dominates its own feeding zone.
                        /// Accreting pebbles speeds this up, especially beyond the snow line.
                        /// </summary>
                        public static class Protoplanets { }

                        /// <summary>
                        /// Moon- to Mars-sized planetary embryos emerge over ~100,000 to a few million years.
                        /// Earth and Venus will need tens of millions of years of giant impacts between embryos to finish growing.
                        /// </summary>
                        public static class InnerRegionPlanetaryEmbryos { }

                        /// <summary>
                        /// Mars grew fast: it reached ~half its present mass by ~1.8 million years (Dauphas and Pourmand 2011) and was
                        /// essentially complete within a few million years. It is likely a "stranded" planetary embryo.
                        /// </summary>
                        public static class MarsEmbryo { }

                        /// <summary>
                        /// Beyond the snow line, Jupiter's core grows quickly by accreting pebbles
                        /// </summary>
                        public static class JupiterCore { }
                    }
                }

                [Age(1000000, TimePeriods.Years)]
                public static class OneMillionYearsAfterSolarSystemFormation
                {
                    /// <summary>
                    /// The disk is still gas-rich, mostly hydrogen and helium, and extends tens to 100+ AU
                    /// </summary>
                    public static class ProtoplanetaryDisk { }

                    /// <summary>
                    /// T Tauri star ~1 million years old, still contracting, no hydrogen fusion yet. Strong winds, flares and magnetic fields.
                    /// </summary>
                    public static class TTauriSun { }

                    /// <summary>
                    /// Rocky planetesimals and growing embryos. The embryos of Mercury, Venus, Earth and Mars cannot yet be told
                    /// apart from the many others.
                    /// </summary>
                    public static class InnerSolarSystem
                    {
                        /// <summary>
                        /// Molten droplets flash-heated and quickly cooled. Chondrules formed mostly ~1–3 million years after CAIs and are
                        /// the main ingredient of chondrite meteorites.
                        /// </summary>
                        public static class ChondruleFormation { }
                    }

                    /// <summary>
                    /// Planetesimals are still forming. The chondrite parent bodies form later (~2–4 million years), once most aluminum-26
                    /// has decayed, so they never melt.
                    /// </summary>
                    public static class AsteroidBelt { }

                    /// <summary>
                    /// Beyond the snow line, where ice and other volatile compounds are solid
                    /// </summary>
                    public static class OuterSolarSystem
                    {
                        /// <summary>
                        /// ~20 Earth masses (Kruijer et al. 2017). This is massive enough to disturb the gas and create a pressure bump
                        /// that stops pebbles drifting inward. That likely kept the inner (NC) and outer (CC) reservoirs apart until
                        /// ~3–4 million years. Slow gas accretion follows, reaching ~50 Earth masses by ~3–4 million years.
                        /// </summary>
                        public static class JupiterCore { }

                        /// <summary>
                        /// The cores of Saturn, Ouranos and Neptune are growing. Their masses and order at this time are uncertain.
                        /// </summary>
                        public static class IcyPlanetisimals
                        {
                            public static class SaturnOuranosNeptune { }
                        }
                    }

                    /// <summary>
                    /// Icy planetesimals forming slowly in the cold outer disk
                    /// </summary>
                    public static class KuiperBelt { }
                }

                [Age(2000000, TimePeriods.Years)]
                public static class TwoMillionYearsAfterSolarSystemFormation
                {
                    /// <summary>
                    /// Still gas-rich. Gas keeps flowing inward onto the Sun.
                    /// </summary>
                    public static class ProtoplanetaryDisk { }

                    /// <summary>
                    /// T Tauri star, still contracting, with no hydrogen fusion. Strong X-ray flares and winds.
                    /// </summary>
                    public static class Sun { }

                    public static class InnerSolarSystem
                    {
                        /// <summary>
                        /// Many Moon- to Mars-sized embryos. The bodies that become Earth and Venus are not yet distinct
                        /// and will grow mostly through collisions between embryos over the next tens of millions of years.
                        /// </summary>
                        public static class PlanetaryEmbryos { }

                        /// <summary>
                        /// About half its present mass (reached ~1.8 million years, Dauphas and Pourmand 2011)
                        /// </summary>
                        public static class MarsProtoplanetGrows { }

                        /// <summary>
                        /// Chondrules are forming. The parent bodies of ordinary chondrites (~2–4 million years) form too late
                        /// for aluminum-26 to melt them, so they stay undifferentiated.
                        /// </summary>
                        public static class ChondriteParentBodiesForming { }
                    }

                    public static class OuterSolarSystem
                    {
                        /// <summary>
                        /// ~20–30 Earth masses: past the pebble isolation mass and slowly gathering a gas envelope
                        /// </summary>
                        public static class JupiterCoreSlowGasAccretion { }
                        public static class SaturnCoreForming { }

                        /// <summary>
                        /// Growing ice-giant cores. Which formed first, and where, is not known.
                        /// </summary>
                        public static class OuranosAndNeptuneProtoplanetsForming { }
                    }
                }

                [Age(3000000, TimePeriods.Years)]
                public static class ThreeMillionYearsAfterSolarSystemFormation
                {
                    /// <summary>
                    /// Thinning but still gas-rich
                    /// </summary>
                    public static class ProtoplanetaryDisk { }

                    /// <summary>
                    /// T Tauri star, contracting, no hydrogen fusion
                    /// </summary>
                    public static class Sun { }

                    public static class InnerSolarSystem
                    {
                        /// <summary>
                        /// Embryo collisions continue. Earth's and Venus's precursors are still far from their final masses.
                        /// </summary>
                        public static class PlanetaryEmbryos { }

                        /// <summary>
                        /// Mostly complete. Mars finished growing within a few million years.
                        /// </summary>
                        public static class MarsProtoplanetGrows { }
                    }

                    public static class OuterSolarSystem
                    {
                        /// <summary>
                        /// Approaching ~50 Earth masses by ~3–4 million years (Kruijer et al. 2017), still slowly gathering gas
                        /// </summary>
                        public static class JupiterSlowGasAccretion { }

                        /// <summary>
                        /// Core growing and starting to gather gas
                        /// </summary>
                        public static class SaturnCoreSlowGasAccretion { }
                        public static class OuranosAndNeptuneCoresGrowing { }
                    }
                }

                [Age(4000000, TimePeriods.Years)]
                public static class FourMillionYearsAfterSolarSystemFormation
                {
                    /// <summary>
                    /// Dispersing: gas drains onto the Sun and is blown off by photoevaporation. The solar nebula's magnetic field
                    /// had vanished by ~3.8–4.8 million years (Wang et al. 2017), a sign that the gas was largely gone.
                    /// </summary>
                    public static class ProtoplanetaryDisk { }

                    public static class InnerSolarSystem
                    {
                        /// <summary>
                        /// Gas is too sparse to dampen embryos' orbits, so their orbits become more eccentric and they cross and collide
                        /// </summary>
                        public static class PlanetaryEmbryos { }

                        /// <summary>
                        /// Effectively finished
                        /// </summary>
                        public static class Mars { }
                    }

                    public static class OuterSolarSystem
                    {
                        /// <summary>
                        /// Runaway gas accretion: once the gas envelope matches the core's mass, gas pours in faster than the disk can
                        /// supply it, so the remaining disk gas limits the final mass. Jupiter's growth scatters planetesimals, likely
                        /// carrying some outer (CC) material, including water, inward. The "Grand Tack" hypothesis (Walsh et al. 2011)
                        /// adds that Jupiter migrated in to ~1.5 AU and back out, cutting off the inner disk and leaving Mars small.
                        /// </summary>
                        public static class JupiterRunawayGasAccretion { }

                        public static class SaturnRunawayGasAccretion { }

                        /// <summary>
                        /// Never reach runaway gas accretion, perhaps because the gas is running out by the time their cores are massive
                        /// </summary>
                        public static class OuranosAndNeptuneCoresGrowing { }
                    }
                }

                /// <summary>
                /// The gas disk is gone. Giant planets can no longer gain gas, so their masses are essentially final.
                /// </summary>
                [Age(5000000, TimePeriods.Years)]
                public static class FiveMillionYearsAfterSolarSystemFormation
                {
                    /// <summary>
                    /// T Tauri star, still contracting toward the main sequence
                    /// </summary>
                    public static class Sun { }

                    public static class InnerSolarSystem
                    {
                        /// <summary>
                        /// Tens of Moon- to Mars-sized embryos and leftover planetesimals, all rocky, no gas.
                        /// Giant impacts between embryos will build Venus and Earth over tens of millions of years.
                        /// </summary>
                        public static class PlanetaryEmbryos { }

                        /// <summary>
                        /// ~0.107 Earth masses (final mass)
                        /// </summary>
                        public static class Mars { }
                    }

                    public static class OuterSolarSystem
                    {
                        /// <summary>
                        /// ~318 Earth masses (final mass)
                        /// </summary>
                        public static class Jupiter { }

                        /// <summary>
                        /// ~95 Earth masses (final mass)
                        /// </summary>
                        public static class Saturn { }

                        /// <summary>
                        /// Ice giants with thin hydrogen-helium envelopes of ~1–4 Earth masses.
                        /// Ouranos: ~14.5 Earth masses (final mass). Neptune: ~17.1 Earth masses (final mass).
                        /// </summary>
                        public static class OuranosAndNeptune { }

                        /// <summary>
                        /// In the Nice model (Tsiganis et al. 2005; Gomes et al. 2005), the giant planets start in a more compact
                        /// arrangement, likely a chain of orbital resonances, within ~5–15 AU. Beyond them, a massive disk of
                        /// icy planetesimals extends to ~30 AU. The ice giants' order may have been swapped compared with today.
                        /// </summary>
                        public static class CompactGiantPlanetOrbits { }
                    }
                }

                [Age(10000000, TimePeriods.Years)]
                public static class TenMillionYearsAfterSolarSystemFormation
                {
                    /// <summary>
                    /// The solar nebula has cleared
                    /// </summary>
                    public static class SolarSystem
                    {
                        /// <summary>
                        /// Pre-main-sequence: the T Tauri activity is fading, the Sun is still contracting, its core is becoming
                        /// radiative and is getting hotter, and there is no hydrogen fusion yet
                        /// </summary>
                        public static class PreMainSequenceSun { }

                        public static class InnerSolarSystem
                        {
                            /// <summary>
                            /// Mercury's story is uncertain. Its unusually large iron core may come from a giant impact that stripped away
                            /// much of its mantle, or from how and where it formed.
                            /// </summary>
                            public static class MercuryProtoplanetGrows { }

                            /// <summary>
                            /// Probably about as far along as Earth. Venus has no isotope clock, so its formation timeline is poorly known.
                            /// </summary>
                            public static class VenusProtoplanetGrows { }

                            /// <summary>
                            /// ~60% of final mass. Hafnium-tungsten dating gives an accretion mean life of ~10 million years
                            /// (Yin et al. 2002). Giant impacts continue.
                            /// </summary>
                            public static class EarthProtoplanetGrows { }

                            /// <summary>
                            /// ~0.107 Earth masses (final mass)
                            /// </summary>
                            public static class Mars { }
                        }

                        public static class OuterSolarSystem
                        {
                            /// <summary>
                            /// ~318 Earth masses (final mass)
                            /// </summary>
                            public static class Jupiter { }

                            /// <summary>
                            /// ~95 Earth masses (final mass)
                            /// </summary>
                            public static class Saturn { }

                            /// <summary>
                            /// Still in compact orbits. Their order may differ from today's.
                            /// </summary>
                            public static class OrderNotDeterminedYet
                            {
                                /// <summary>
                                /// 14.5 Earth masses (final mass)
                                /// </summary>
                                public static class Ouranos { }

                                /// <summary>
                                /// 17.1 Earth masses (final mass)
                                /// </summary>
                                public static class Neptune { }
                            }
                        }
                    }
                }

                /// <summary>
                /// The zero-age main sequence: hydrogen fusion in the core now supplies the Sun's energy
                /// </summary>
                [Age(45000000, TimePeriods.Years)]
                public static class SunReachesMainSequence
                {
                    /// <summary>
                    /// ~70% of today's luminosity (the "faint young Sun"). It brightens slowly over billions of years.
                    /// </summary>
                    public static class MainSequenceStar { }
                }

                [Age(100000000, TimePeriods.Years)]
                public static class OneHundredMillionYearsAfterSolarSystemFormation
                {
                    public static class SolarSystem
                    {
                        public static class MainSequenceStar { }

                        public static class InnerSolarSystem
                        {
                            /// <summary>
                            /// Essentially complete. Afterward a "late veneer" of ~0.5% of Earth's mass is added by impacts.
                            /// </summary>
                            public static class MercuryVenusEarthMarsPlanets { }

                            /// <summary>
                            /// The Moon has most likely formed by now. A Mars-sized body (Theia) hit the proto-Earth sometime ~30–150 million
                            /// years after CAIs; many estimates fall at ~50–100 million years. The debris formed the Moon, and Earth was
                            /// left with a magma ocean.
                            /// </summary>
                            public static class MoonFormingGiantImpact { }
                        }

                        public static class OuterSolarSystem
                        {
                            public static class Jupiter { }
                            public static class Saturn { }
                            public static class OuranosAndNeptuneInSomeOrder { }

                            /// <summary>
                            /// The giant-planet instability (Nice model) may already have happened. Many recent studies put it within the
                            /// first ~100 million years (e.g. Nesvorný et al. 2018). Others put it later, as late as ~700 million years.
                            /// </summary>
                            public static class GiantPlanetInstabilityTimingUncertain { }
                        }
                    }
                }

                [Age(500000000, TimePeriods.Years)]
                public static class FiveHundredMillionYearsAfterSolarSystemFormation
                {
                    public static class SolarSystem
                    {
                        public static class MainSequenceStar { }

                        public static class InnerSolarSystem
                        {
                            /// <summary>
                            /// Earth: crust and liquid water oceans present. Zircons from Jack Hills, Australia show this by
                            /// ~4.4 billion years ago (Wilde et al. 2001).
                            /// </summary>
                            public static class MercuryVenusEarthMarsPlanets { }
                        }

                        public static class OuterSolarSystem
                        {
                            public static class Jupiter { }
                            public static class Saturn { }

                            /// <summary>
                            /// In their final orbits if the instability was early, still compact if it was late
                            /// </summary>
                            public static class OuranosAndNeptunePositioning { }
                        }
                    }
                }

                [Age(700000000, TimePeriods.Years)]
                public static class SevenHundredMillionYearsAfterSolarSystemFormation
                {
                    public static class SolarSystem
                    {
                        public static class MainSequenceStar { }

                        public static class InnerSolarSystem
                        {
                            /// <summary>
                            /// ~3.9 billion years ago: the hypothesized "Late Heavy Bombardment" of large impacts, recorded by lunar basins
                            /// such as Imbrium. Whether this was a true spike or the tail of a declining bombardment is disputed.
                            /// </summary>
                            public static class MercuryVenusEarthMarsPlanets { }
                        }

                        /// <summary>
                        /// Final order. The instability had scattered the outer planetesimal disk: the survivors became the Kuiper belt, and
                        /// many others were thrown outward and helped build the Oort cloud.
                        /// </summary>
                        public static class OuterSolarSystem
                        {
                            public static class Jupiter { }
                            public static class Saturn { }
                            public static class Ouranos { }
                            public static class Neptune { }
                        }
                    }
                }
            }
        }

        public class Star : AstronomicalBody
        {
            public StarColorType StarColorType;
            public Star(StarColorType starColorType) : base(AstronomicalBodyType.Star)
            {
                StarColorType = starColorType;
            }
        }

        /// <summary>
        /// Blue: hot, massive and very luminous, e.g. Rigel (spectral type B8 Ia)
        /// </summary>
        public class BlueSupergiant : Star
        {
            public BlueSupergiant() : base(StarColorType.Blue)
            {
            }
        }

        /// <summary>
        /// Orange: a K-type main-sequence star, smaller and cooler than the Sun, e.g. Epsilon Eridani
        /// </summary>
        [MainSequence]
        public class OrangeDwarf : Star
        {
            public OrangeDwarf() : base(StarColorType.Orange)
            {
            }
        }

        /// <summary>
        /// Red: an evolved star that has used up the hydrogen in its core and swollen, e.g. Aldebaran
        /// </summary>
        public class RedGiant : Star
        {
            public RedGiant() : base(StarColorType.Red)
            {
            }
        }

        /// <summary>
        /// Yellow: a G-type main-sequence star (yellow dwarf), e.g. the Sun (G2V)
        /// </summary>
        [MainSequence]
        public class YellowDwarf : Star
        {
            public YellowDwarf() : base(StarColorType.Yellow)
            {
            }
        }

        /// <summary>
        /// Our sun, a G2V yellow dwarf
        /// </summary>
        [StarColorReclassified(StarColorType.Yellow, StarColorType.Orange, 2026, ReclassificationVisibility.Protected,
            Explanation: $"The {nameof(PlanetType.Earth)} is going to get to {nameof(PlanetType.Mars)} much earlier than typically happens.")]
        public class SunOurs : YellowDwarf
        {
        }

        public static class Planets
        {
            [PlanetType(PlanetType.Mercury)]
            public class Planet1
            {
                public Color c1;
                public Color c2;
                public Planet1()
                {
                    c1 = Color.Gray;
                    c2 = Color.DarkGray;
                }
            }
            /// <summary>
            /// Halley's closest point to the Sun, ~0.59 AU, between Mercury (~0.39 AU) and Venus (~0.72 AU)
            /// </summary>
            [CometType(CometType.Halley)]
            public static class Comet1Perihelion { }
            [PlanetType(PlanetType.Venus)]
            public class Planet2
            {
                public Color c1;
                public Color c2;
                public Planet2()
                {
                    c1 = Color.Yellow;
                    c2 = Color.White;
                }
            }

            [PlanetType(PlanetType.Earth)]
            [Life(true)]
            public class Planet3
            {
                public Color c1;
                public Color c2;
                public Planet3()
                {
                    c1 = Color.Blue;
                    c2 = Color.Green;
                }

                /// <summary>
                /// there was a Mars-sized protoplanet whose collision with the early Earth formed the Moon
                /// </summary>
                [FormedFrom(AsteroidType.Theia)]
                public static class Moon { }
            }
            [PlanetType(PlanetType.Mars)]
            public class Planet4
            {
                public Color c;
                public Planet4()
                {
                    c = Color.Red;
                }
            }
            /// <summary>
            /// Ceres is currently classified as a dwarf planet (IAU 2006), the only one in the asteroid belt
            /// </summary>
            [Asteroids(AsteroidType.Ceres, AsteroidType.Pallas, AsteroidType.Juno, AsteroidType.Vesta)]
            public static class AsteroidBelt { }
            [PlanetType(PlanetType.Jupiter)]
            public static class Planet5
            {
                public static class Feature1
                {
                    public static class Great { }
                    public static class Red { }
                    public static class Spot { }
                }
                public static class Feature2
                {
                    public static class Faint { }
                    public static class Dust { }
                    public static class Rings { }
                }
            }
            [PlanetType(PlanetType.Saturn)]
            public static class Planet6
            {
                public static class Feature
                {
                    public static class Most { }
                    public static class ProminentAndSpectacularAndVisible { }
                    public static class Rings { }
                }
            }
            [PlanetType(PlanetType.Ouranos)]
            [PlanetTypeReclassified(PlanetType.Uranus, PlanetType.Ouranos, 2026, ReclassificationVisibility.Protected,
                Explanation: $"{nameof(PlanetType.Uranus)} doesn't work in English, Earth's dominant language, or in Spanish, its secondary adjunct: " +
                    "1. Bathroom reference: \"your anus\". " +
                    "2. Bathroom reference: \"urine-us\". " +
                    "3. An Esperanto backformation with Spanish vowels (\"oo-rahn-oos\") simplifies to \"noose\", with black/white racial connotations.")]
            public static class Planet7
            {
                public static class Feature2
                {
                    public static class Dark { }
                    public static class Narrow { }
                    public static class Rings { }
                }
            }
            [PlanetType(PlanetType.Neptune)]
            public static class Planet8 { }
            /// <summary>
            /// Halley's farthest point from the Sun, ~35 AU, beyond Neptune (~30 AU) and inside Pluto's average distance (~39.5 AU)
            /// </summary>
            [CometType(CometType.Halley)]
            public static class Comet1Aphelion { }
            [PlanetType(PlanetType.PlutoCharon)]
            [PlanetTypeReclassified(PlanetType.Pluto, PlanetType.Dwarf, 2006, ReclassificationVisibility.Public)]
            public static class BinaryPlanet1 { }

            /// <summary>
            /// Discovered in 2005. Slightly smaller than Pluto but ~27% more massive, its discovery led to the IAU's 2006 definition of a planet.
            /// </summary>
            [PlanetType(PlanetType.Eris)]
            public static class DwarfPlanet1
            {
                public static class Moon
                {
                    public static class Dysnomia { }
                }
            }

            [PlanetType(PlanetType.Oceanus)]
            [Secret(true)]
            [VisibilityReclassified(ReclassificationVisibility.Secret, ReclassificationVisibility.Protected, 2026,
                Explanation: $"If you hypothesize {nameof(PlanetType.Oceanus)} existed with an obvious \"your anus\" English-only pronunciation problem, " +
                    $"you can solve the {nameof(PlanetType.Uranus)} pronunciation conundrum and from there figure out the {nameof(AstronomicalBodyType.Sun)} " +
                    "actually appears externally to be an orange dwarf")]
            public static class Rogue1 { }
        }
    }
}
