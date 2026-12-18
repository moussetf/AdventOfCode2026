import sys

import numpy as np

lines = [line.strip() for line in sys.stdin]


# First compute all nodes
nodes: set[str] = set()
for line in lines:
    match line.split(" "):
        case [n1, "is", "between", n2, "and", n3]:
            nodes.add(n1)
            nodes.add(n2)
            nodes.add(n3)
        case [n1, "is", "at", _]:
            nodes.add(n1)
        case [n1, "is", _, "from", n2]:
            nodes.add(n1)
            nodes.add(n2)
node_idx = {n: k for k, n in enumerate(nodes)}


def split(pos: str) -> tuple[int, int]:
    parts = pos.split(",")
    return (int(parts[0]), int(parts[1]))


# Compute system of linear equations
n = len(node_idx)
rows: list[list[int]] = []
b: list[list[int]] = []

for line in lines:
    row = [0] * n
    valuex = 0
    valuey = 0
    match line.split(" "):
        case [n1, "is", "between", n2, "and", n3]:
            row[node_idx[n1]] = 2
            row[node_idx[n2]] = -1
            row[node_idx[n3]] = -1
        case [n1, "is", "at", pos]:
            row[node_idx[n1]] = 1
            valuex, valuey = split(pos)
        case [n1, "is", pos, "from", n2]:
            row[node_idx[n1]] = 1
            row[node_idx[n2]] = -1
            valuex, valuey = split(pos)
        case _:
            continue
    rows.append(row)
    b.append([valuex, valuey])

# Solve the systems for X and Y
arrm = np.array(rows)
arrb = np.array(b)
sol = np.linalg.lstsq(arrm, arrb)[0]
shovel = sol[node_idx["SHOVEL"]]
x = sol[node_idx["X"]]
print(f"Part 1: {int(shovel[0])},{int(shovel[1])}")
print(f"Part 2: {int(x[0])},{int(x[1])}")
