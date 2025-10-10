import random


def input_array():
    n = int(input("Введіть розмір масиву: "))
    arr = [random.randint(-n, n) for _ in range(n)]
    return arr


def process_array(arr):

    positive_indices = [i for i, x in enumerate(arr) if x > 0]

    left = 0
    right = len(positive_indices) - 1


    while left < right:
        i = positive_indices[left]
        j = positive_indices[right]
        arr[i], arr[j] = arr[j], arr[i]
        left += 1
        right -= 1

    return arr


def output_array(arr, message="Масив:"):
    print(message, arr)


def main():
    arr = input_array()
    output_array(arr, "Початковий масив:")
    arr = process_array(arr)
    output_array(arr, "Оброблений масив:")


main()
