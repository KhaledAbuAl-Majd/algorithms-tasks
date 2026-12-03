
var nodeA = new Node("A");
var nodeB = new Node("B");
var nodeC = new Node("C");
var nodeD = new Node("D");
var nodeE = new Node("E");

AddEdge(nodeA, nodeB);
AddEdge(nodeA, nodeC);
AddEdge(nodeB, nodeD);
AddEdge(nodeC, nodeD);
AddEdge(nodeD, nodeE);

List<Node> graph = [nodeA, nodeB, nodeC, nodeD, nodeE];

Console.WriteLine("Graph: ");
Print(graph);

void AddEdge(Node from, Node to)
{
    from.Neighbors.Add(to);
    to.Neighbors.Add(from);
}

void Print(List<Node> graph)
{
    foreach (var node in graph)
    {
        var neighbors = string.Join(", ", node.Neighbors.Select(n => n.Name));
        Console.WriteLine($"{node.Name} -> {neighbors}");
    }
}

class Node
{
    public string Name { get; set; }
    public List<Node> Neighbors { get; set; } = [];

    public Node(string name)
    {
        Name = name;
    }
}
