using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Maze_Game_Project
{
    public interface IMazeObject
    {
        char Icon { get; } // The Shape of The Maze Object
        bool IsSolid { get; } // Movement Block
    }
}
