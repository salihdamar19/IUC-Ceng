def astar(graph, heuristic, start, end):

    #Başlangıç veya bitiş graph'ta yoksa yol da yoktur
    if start not in graph or end not in graph:
        return None, float("inf")

    distance = {}   #g(n): başlangıçtan düğüme bilinen en kısa mesafe
    parent = {}
    visited = set()

    #Başlangıç distance ve parent'ları ayarladık
    for vertex in graph:
        distance[vertex] = float("inf")
        parent[vertex] = None

    distance[start] = 0

    while len(visited) < len(graph):

        #f(n) = g(n) + h(n) değeri en küçük olan vertex'i bulduk
        current = None
        min_f = float("inf")
        for vertex in graph:
            if vertex not in visited:
                f = distance[vertex] + heuristic[vertex]
                if f < min_f:
                    current = vertex
                    min_f = f

        #Ulaşılabilecek başka düğüm kalmadı, hedefe yol yok
        if current is None:
            return None, float("inf")

        #Heuristic tutarlı olduğu için hedef seçildiği anda en kısa yol bulunmuştur
        if current == end:
            break

        visited.add(current)

        for neighbor, weight in graph[current].items():
            new_distance = distance[current] + weight

            if new_distance < distance[neighbor]:
                distance[neighbor] = new_distance
                parent[neighbor] = current

    #Hedeften başlangıca parent'ları takip ederek yolu oluşturduk
    path = []
    current = end
    while current is not None:
        path.insert(0, current)
        current = parent[current]

    return " -> ".join(path), distance[end]


if __name__ == "__main__":
    graph = {
        "A": {"B": 4, "C": 2},
        "B": {"A": 4, "C": 1, "D": 5},
        "C": {"A": 2, "B": 1, "D": 8, "E": 10},
        "D": {"B": 5, "C": 8, "E": 2, "F": 6},
        "E": {"C": 10, "D": 2, "F": 3},
        "F": {"D": 6, "E": 3}
    }

    heuristic = {
        "A": 10,
        "B": 8,
        "C": 9,
        "D": 4,
        "E": 2,
        "F": 0
    }

    path, cost = astar(graph, heuristic, "A", "F")
    print(path)
    print(cost)
