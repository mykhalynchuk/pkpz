import random
def main():
    x=10
    y = 3.5
    name = "Oksana"
    isActive = True
    arr = [1, 2, 3, 4, 5]

    print("==== 1.Початкові дані ====")
    print("x=", x, "| y = ", y, "|name = ", name, "| isActive = ", isActive)
    print("arr = ", arr)

    print("\n==== 2. Ввід даних ====")
    n = int(input("Введіть число n:"))
    text = input("Введіть якийсь рядок:")
    print("Ви вивели:", n, "та", text)

    print("\n==== 3.Оператори вибору ====")
    if n>0:
        print("n додатнє")
    elif n<0:
        print("n від'ємне число")
    else:
        print("n дорівнює 0")

    print("\n==== 4.Цикл for ====")
    for i in range(1, 6):
        print(("Інтеграція №", i))

    print("\n==== 5. Цикл while ====")
    counter = 0
    while counter < 3 :
        print("counter = ", counter)
        counter += 1

    print("\n==== 6.Масиви ====")
    size = int(input("Введіть розмір масиву:"))
    numbers = [random.randint(-10, 10) for _ in range(size)]
    print("Згенерований масив:", numbers)

    print("Елементи масиву:")
    for num in numbers:
        print (num, end=" ")
    print()

    maxNum = max(numbers)
    print("Найбільший елемент:", maxNum)

    print("\n==== 7. Числа більше 0 ==== ")
    positives = [num for num in numbers if num>0 ]
    print("Додатні елементи:", positives)








main()