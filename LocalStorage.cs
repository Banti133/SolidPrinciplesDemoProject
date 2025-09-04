using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciplesDemoProject
{
    public class LocalStorage : IMusicSource
    {
        public void PlayTrack(string trackName)
        {
            Console.WriteLine($"Playing {trackName} from local storage...");
        }
    }
}
