using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciplesDemoProject
{
    public class MusicPlayer
    {
        private readonly IMusicSource _source; //dependency injection 

        public MusicPlayer(IMusicSource source)
        {
            _source = source;
        }

        public void Play(string name)
        {
            _source.PlayTrack(name);
        }
    }
}
