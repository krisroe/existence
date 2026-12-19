using Existence.Earth.Countries.UnitedStates;
using Existence.Earth.Human.People;
using System;
namespace Existence.Earth.FieldsOfStudy.Biology
{
    public class IsAliveAttribute : Attribute
    {
        public bool IsAlive { get; set; }
        public IsAliveAttribute(bool isAlive)
        {
            this.IsAlive = IsAlive;
        }
    }

    public class PregnancyConceptionTime : Attribute
    {
        public DateTime ConceptionTime { get; set; }
        public PregnancyConceptionTime(int Year, int Month, int Day, int Hour, int Minute)
        {
            this.ConceptionTime = new DateTime(Year, Month, Day, Hour, Minute, 0);
        }
    }

    public enum SexDriveStatus
    {
        None,
        Low,
        Normal,
        High,
    }

    public class CurrentSexDriveAttribute : Attribute
    {
        public SexDriveStatus SexDriveStatus { get; set; }
        public CurrentSexDriveAttribute(SexDriveStatus SexDriveStatus)
        {
            this.SexDriveStatus = SexDriveStatus;
        }
    }

    public enum Fingers
    {
        LeftThumb = 1,
        LeftIndex = 2,
        LeftPointer = 3,
        LeftMiddle = 3,
        LeftRing = 4,
        LeftPinkie = 5,
        RightThumb = 6,
        RightIndex = 7,
        RightPointer = 8,
        RightMiddle = 8,
        RightRing = 9,
        RightPinkie = 10,
    }
}
