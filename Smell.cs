using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace LinkChain
{
    internal class Smell
    {
        private string essenceName;
        private int intensity;// from 1 to 10 - full num
        private int concentrationEssence; //percentages - %

        public Smell(string essenceName, int intensity, int concentrationEssence)
        {
            this.essenceName = essenceName;
            this.intensity = intensity;//as writen in project file - no need to check if amount of intensty is actually 1 to 10.
            this.concentrationEssence = concentrationEssence;//as writen in project file - no need to check if percentages of concertration is actually 1 to 100 percent.
        }
        public Smell(Smell other)
        {
            this.essenceName = other.essenceName;
            this.intensity = other.intensity;
            this.concentrationEssence = other.concentrationEssence;
        }

        public string GetEssemceName()
        {
            return this.essenceName;
        }
        public int GetIntensity()
        {
            return this.intensity;
        }
        public int GetConcentrationEssence()
        {
            return this.concentrationEssence;
        }

        public bool IsSame(Smell other)
        {
            if ((other.essenceName == this.essenceName) && (other.intensity == this.intensity))
                return true;
            else
                return false;
        }

        public override string ToString()
        {
            return "Essence name: " + this.essenceName + "\n" +
                   "Intensity: " + this.intensity + "\n" +
                   "Concentration in essence: " + this.concentrationEssence;
        }
    }
}
