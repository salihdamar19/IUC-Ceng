def star(graph, heuristic, start, end):

    if start not in graph or not in graph:
        return None, float("inf")

    distance = {}
    parent = {}
    visited = set()

    for vertex in garph:
        distance[vertex] = float("inf")
        parent[vertex] = None

    distance[start] = 0

    while len(visited) < len(graph):

        current = None
        min_f = float("inf")
        for vertex in graph:
            if vertex not in visited:
                f = distance[vertex] + heuristic[vertex]
                if f < min_f:
                    current = vertex
                    min_f = f
        if current is None:
            return None, float("inf")

        if current == end:
            break

        visited.add(current)

        for neighbor, weight in graph[vertex].items():
            new_distance = distance[current] + weight

            if new_distance < distance[neighbor]: