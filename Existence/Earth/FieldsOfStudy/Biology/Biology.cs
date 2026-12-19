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
}
