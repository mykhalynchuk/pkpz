import random

row = 4
col = 5
matrix = [[random.randint(-20, 20) for _ in range(col)] for _ in range(row)]
for r in matrix:
    print (" ".join(f"{x:3}" for x in r))

for i in range(row):
    maxElem = matrix[i][0]
    for j in range(col):
        if matrix[i][j] > maxElem :
            maxElem = matrix[i][j]
    print(f"Максимальний елемент у рядку {i +1}: {maxElem}")

for j in range(col):
    colSum = sum(matrix[i][j] for i in range(row))
    print(f"Сума стовпця {j +1}: {colSum}")
negElem=0
for row in matrix:
    for num in row:
        if num <0 :
            negElem+=1

print(f"Кількість від'ємних елементів: {negElem}")






