using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TemperatureConverterMaui.Models
{
    public class ConvertTemperature
    {
        private readonly Dictionary<string, float>
            _convertToDegree = new() //Degree dictionary where we save our temperatures
            {
                ["ºC"] = 32.00f,//Temperature to Degrees
                ["°F"] = (9 / 5) + 32f //Temperature to Fereinhent
            };

        public IReadOnlyDictionary<string, float>
            ToDegree => _convertToDegree;
        //the public IReadOnlyDictionary we create a new variable ToDegree wich receives the same attributes than _convertToDegree List, where we have Degrees and Fereinhent temperature
        //

        //GetTemperature method allow returns our temperature in a string
        public IEnumerable<string> GetTemperatures() =>
            _convertToDegree.Keys.OrderBy(k => k); //show the temperature in alphabetic orde

    
        public bool SupportedTemperature(string code) =>
            _convertToDegree.ContainsKey(code); //verify if the typed value its or not a float number
        

        public float Convert(float temperature, string from, string to)
        {
            var toDegrees = temperature * (9 / 5) + 32f;
            return toDegrees;
        }


    }
}
