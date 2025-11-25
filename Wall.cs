using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Maze_Game_Project
{
    public class Wall : IMazeObject
    {
        public char Icon  => '#';
        public bool IsSolid  => true;
    }
}
