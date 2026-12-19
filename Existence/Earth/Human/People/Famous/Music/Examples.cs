using Existence.Earth.FieldsOfStudy.Cosmology.Astrology;
using Existence.Earth.Human.People;
using Existence.Time;

namespace Existence.Earth.People.Famous.Music
{
    public static class Examples
    {
        [AstrologicalSign(AstrologicalSigns.Sagittarius)]
        [BirthDate(1989, 12, 13)]
        [SexAndGender(Sexes.Female)]
        private static class TaylorSwift { }

        [BirthDate(1947, 3, 25)]
        [Sex(Sexes.Male)]
        private static class EltonJohn { }

        [BirthDate(1949, 5, 9)]
        [Sex(Sexes.Male)]
        private static class BillyJoel { }

        [BirthDate(1932, 2, 26)]
        [Sex(Sexes.Male)]
        private static class JohnnyCash { }

        [BirthDate(1946, 9, 5)]
        [Sex(Sexes.Male)]
        private static class FreddieMercury { }
    }
}
