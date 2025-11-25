namespace Maze_Game_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var maze = new Maze(40, 20);

            while (true)
            {
                maze.DrawMaze();
                maze.MovePlayer();
            }
        }
    }
}
