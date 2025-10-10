import random


def create_salary_matrix(persons, months):
    return [[random.randint(100, 1000) for _ in range(months)] for _ in range(persons)]


def print_salary_matrix(matrix):
    print("Матриця зарплат (рядок = працівник, стовпець = місяць):")
    for i, row in enumerate(matrix, start=1):
        print(f"Працівник {i}: ", " ".join(map(str, row)))


def average_salary(matrix, person_index):
    months = len(matrix[0])
    return round(sum(matrix[person_index]) / months, 2)


def main():
    persons = 10
    months = 12

    matrix = create_salary_matrix(persons, months)
    print_salary_matrix(matrix)

    row_index = int(input("\nОберіть працівника (1-6): "))

    if 1 <= row_index <= persons:
        avg = average_salary(matrix, row_index - 1)
        print(f"Середня зарплата за рік для працівника {row_index}: {avg}")
    else:
        print("Такого працівника не існує!")


main()
