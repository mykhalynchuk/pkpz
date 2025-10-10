import random   # модуль для генерації випадкових чисел

def main():
    n = int(input("Введіть кількусть елементів у масиві"))
    arr = [random.randint(-30, 30) for _ in range(n)]
    print(arr)

    indeces = [i for i, x in enumerate(arr) if x%3==0]
    left = 0
    right = len(indeces) -1

    while left< right:
        i = indeces[left]
        j = indeces[right]
        arr[i], arr[j] = arr [j], arr[i]
        left+=1
        right-=1
    print(arr)

    arrey = []



main()
