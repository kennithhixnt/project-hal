using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(LineRenderer))]
public class PowerNode : MonoBehaviour
{
	public List<PowerNode> connections = new List<PowerNode>();
	private LineRenderer line;

	void Start()
	{
		line = GetComponent<LineRenderer>();
		line.positionCount = 0;
	}

	public void ConnectTo(PowerNode other)
	{
		connections.Add(other);
		UpdateLines();
	}

	void UpdateLines()
	{
		line.positionCount = connections.Count * 2;

		for (int i = 0; i < connections.Count; i++)
		{
			line.SetPosition(i * 2, transform.position);
			line.SetPosition(i * 2 + 1, connections[i].transform.position);
		}
	}
}