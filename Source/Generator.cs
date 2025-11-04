using System.Collections.Generic;
using System.Linq;

using UnityEngine;

public class Generator {
	private int _width = 10;
	private int _height = 10;
	private MazeCell _startCell;

	public Maze GenerateMazeRecursiveBacktracker(int width, int height) {
		_width = width;
		_height = height;
		MazeCell[,] cells = new MazeCell[width, height];
		_startCell = GetRandomStartCell();
		for (int x = 0; x < cells.GetLength(0); ++x) {
			for (int y = 0; y < cells.GetLength(1); ++y) {
				cells[x, y] = new MazeCell { X = x, Y = y };
			}
		}
		RecursiveBacktrackerAlgo(cells);
		Maze maze = new Maze();
		maze.Cells = cells;
		return maze;
	}

	public Maze GenerateMazeAldousBroder(int width, int height) {
		_width = width;
		_height = height;
		MazeCell[,] cells = new MazeCell[width, height];
		_startCell = GetRandomStartCell();
		for (int x = 0; x < cells.GetLength(0); ++x) {
			for (int y = 0; y < cells.GetLength(1); ++y) {
				cells[x, y] = new MazeCell { X = x, Y = y };
			}
		}
		AldousBroderAlgo(cells);
		Maze maze = new Maze();
		maze.Cells = cells;
		return maze;
	}

	private void RecursiveBacktrackerAlgo(MazeCell[,] maze) {
		MazeCell current = _startCell;
		Stack<MazeCell> stack = new();
		do {
			List<MazeCell> unvisitedNeighbours = new();
			int x = current.X;
			int y = current.Y;
			if (x > 0 && !maze[x - 1, y].Visited) {
				unvisitedNeighbours.Add(maze[x - 1, y]);
			}
			if (y > 0 && !maze[x, y - 1].Visited) {
				unvisitedNeighbours.Add(maze[x, y - 1]);
			}
			if (x < _width - 1 && !maze[x + 1, y].Visited) {
				unvisitedNeighbours.Add(maze[x + 1, y]);
			}
			if (y < _height - 1 && !maze[x, y + 1].Visited) {
				unvisitedNeighbours.Add(maze[x, y + 1]);
			}
			if (unvisitedNeighbours.Count > 0) {
				MazeCell chosen = unvisitedNeighbours[Random.Range(0, unvisitedNeighbours.Count)];
				RemoveWall(current, chosen);
				if (current.IsStart) {
					chosen.Feet = 0;
					chosen.IsStart = true;
				}
				else {
					chosen.Feet = current.Feet + 1;
				}
				chosen.Visited = true;
				stack.Push(chosen);
				chosen.IsStart = false;
				current = chosen;
			}
			else {
				current = stack.Pop();
			}
		} while (stack.Count > 0);
	}

	private void AldousBroderAlgo(MazeCell[,] maze) {
		MazeCell current = _startCell;
		current.Visited = true;
		int projectedOneDimensionLength = maze.GetLength(0) * maze.GetLength(1);
		Stack<MazeCell> visitedCells = new();
		List<MazeCell> randomDirectionCells = new();
		visitedCells.Push(current);
		while (visitedCells.Count < projectedOneDimensionLength) {
			int x = current.X;
			int y = current.Y;
			if (x > 0) {
				randomDirectionCells.Add(maze[x - 1, y]);
			}
			if (y > 0) {
				randomDirectionCells.Add(maze[x, y - 1]);
			}
			if (x < _width -1) {
				randomDirectionCells.Add(maze[x + 1, y]);
			}
			if (y < _height -1) {
				randomDirectionCells.Add(maze[x, y + 1]);
			}
			MazeCell chosen = randomDirectionCells[Random.Range(0, randomDirectionCells.Count)];
			if (!chosen.Visited) {
				RemoveWall(current, chosen);
				if (current.IsStart) {
					chosen.Feet = 0;
					chosen.IsStart = true;
				}
				else {
					chosen.Feet = current.Feet + 1;
				}
				chosen.Visited = true;
				visitedCells.Push(chosen);
				chosen.IsStart = false;
			}
			current = chosen;
			randomDirectionCells.Clear();
		}
	}

	private void RemoveWall(MazeCell a, MazeCell b) {
		if (a.X == b.X) {
			if (a.Y > b.Y) {
				a.Bottom = false;
				b.Top = false;
			}
			else {
				b.Bottom = false;
				a.Top = false;
			}
		}
		else {
			if (a.X > b.X) {
				a.Left = false;
				b.Right = false;
			}
			else {
				b.Left = false;
				a.Right = false;
			}
		}
	}

	private MazeCell GetRandomStartCell() {
		MazeCell cell = new MazeCell();
		int x = Random.Range(1, _width - 1);
		int y = Random.Range(1, _height - 1);
		cell.X = x;
		cell.Y = y;
		cell.Feet = 0;
		cell.Visited = true;
		cell.IsStart = true;
		return cell;
	}
}