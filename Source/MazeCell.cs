public class MazeCell {
	public int X;
	public int Y;

	public bool Left = true;
	public bool Right = true;
	public bool Top = true;
	public bool Bottom = true;

	public bool Visited = false;
	public int Feet;

	public bool IsStart = false;
}