using UnityEngine;
using UnityEngine.UI;

public class Spawner : MonoBehaviour {
	private int _width;
	private int _height;

	public Camera mainCamera;
	public GameObject mazeHandler;
	public GameObject startMarkerPrefab;

	public Cell cellPrefab;
	public Vector2 cellSize = new(1, 1);

	public Slider slider;

	public void Start()
		=> SetInitialSize();

	public void SetInitialSize() {
		_width = (int)slider.value;
		_height = (int)slider.value;
	}

	public void GenerateMaze(bool recursiveChosen) {
		foreach (Transform child in mazeHandler.transform) {
			Destroy(child.gameObject);
		}
		Generator generator = new Generator();
		Maze maze;
		if (recursiveChosen) {
			maze = generator.GenerateMazeRecursiveBacktracker(_width, _height);
		}
		else {
			maze = generator.GenerateMazeAldousBroder(_width, _height);
		}
		for (int x = 0; x < maze.Cells.GetLength(0); x++) {
			for (int z = 0; z < maze.Cells.GetLength(1); z++) {
				Cell currentCell = Instantiate(cellPrefab, new Vector3(x * cellSize.x, 0, z * cellSize.y),
					Quaternion.identity);
				if (maze.Cells[x, z].Left == false)
					Destroy(currentCell.left);
				if (maze.Cells[x, z].Right == false)
					Destroy(currentCell.right);
				if (maze.Cells[x, z].Top == false)
					Destroy(currentCell.top);
				if (maze.Cells[x, z].Bottom == false)
					Destroy(currentCell.bottom);
				if (maze.Cells[x, z].Feet == 0 && startMarkerPrefab != null) {
					Instantiate(
						startMarkerPrefab,
						currentCell.transform.position + Vector3.up * 0.5f,
						Quaternion.identity,
						currentCell.transform);
				}
				currentCell.distance.text = maze.Cells[x, z].Feet.ToString();
				currentCell.transform.parent = mazeHandler.transform;
			}
		}
		mainCamera.transform.position = new Vector3(
			_width * cellSize.x / 2,
			Mathf.Max(_width, _height) * 8,
			_height * cellSize.y / 2
		);
	}
}