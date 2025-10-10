import tkinter as tk
from tkinter import messagebox, filedialog
import os


INPUT_FILE = "input.txt"
OUTPUT_FILE = "output.txt"
LOG_FILE = "session_log.txt"


with open(LOG_FILE, "w", encoding="utf-8") as log:
    log.write("Дія 1: додаток запущено\n")


def log_action(action):
    with open(LOG_FILE, "a", encoding="utf-8") as log:
        log.write(action + "\n")


def import_data():
    try:
        if not os.path.exists(INPUT_FILE):
            raise FileNotFoundError("Файл input.txt не знайдено")

        with open(INPUT_FILE, "r", encoding="utf-8") as f:
            data = f.read().strip()

        if not data:
            raise ValueError("Файл порожній, введіть дані")

        parts = data.split()
        if len(parts) != 2:
            raise ValueError("Недопустимий формат даних (очікується два числа)")

        a_str, b_str = parts
        global num1, num2
        num1, num2 = float(a_str), float(b_str)
        input_label.config(text=f"Вхідні дані: {num1}, {num2}")

        log_action("Дія 2: обрано «Імпортувати вхідні дані»")
        messagebox.showinfo("Успіх", "Дані успішно імпортовано!")

    except FileNotFoundError as e:
        messagebox.showerror("Помилка", str(e))
    except ValueError as e:
        messagebox.showerror("Помилка", str(e))
    except Exception as e:
        messagebox.showerror("Невідома помилка", str(e))


def calculate():
    try:
        operation = operation_var.get()
        if num1 is None or num2 is None:
            raise ValueError("Спочатку імпортуйте вхідні дані")

        log_action(f"Дія 3: обрано арифметичну операцію «{operation}»")

        if operation == "+":
            result = num1 + num2
        elif operation == "-":
            result = num1 - num2
        elif operation == "*":
            result = num1 * num2
        elif operation == "/":
            if num2 == 0:
                log_action("Ділення на 0 заборонено")
                raise ZeroDivisionError("Ділення на 0 заборонено")
            result = num1 / num2
        elif operation == "^":
            result = num1 ** num2
        else:
            raise ValueError("Невідома операція")

        result_label.config(text=f"Результат: {result}")
        log_action("Дія 4: обрано «Обчислити вираз»")


        with open(OUTPUT_FILE, "w", encoding="utf-8") as f:
            f.write(f"{num1} {operation} {num2}, Результат: {result}\n")

    except ZeroDivisionError as e:
        messagebox.showerror("Помилка", str(e))
    except Exception as e:
        messagebox.showerror("Помилка", str(e))


def export_result():
    try:
        log_action("Дія 7: обрано «Експортувати результат у файл»")
        messagebox.showinfo("Експорт", f"Результат збережено у файл {OUTPUT_FILE}")
    except Exception as e:
        messagebox.showerror("Помилка", str(e))


def on_close():
    log_action("Дія 8: додаток закрито")
    root.destroy()


root = tk.Tk()
root.title("Арифметичний калькулятор")
root.geometry("400x400")
root.protocol("WM_DELETE_WINDOW", on_close)

num1 = None
num2 = None


operation_var = tk.StringVar(value="+")

tk.Label(root, text="Виберіть арифметичну операцію:").pack(pady=5)
for op in ["+", "-", "*", "/", "^"]:
    tk.Radiobutton(root, text=op, variable=operation_var, value=op).pack(anchor="w")


tk.Button(root, text="Імпортувати вхідні дані", command=import_data).pack(pady=5)
tk.Button(root, text="Обчислити вираз", command=calculate).pack(pady=5)
tk.Button(root, text="Експортувати результат", command=export_result).pack(pady=5)


input_label = tk.Label(root, text="Вхідні дані: (не імпортовано)")
input_label.pack(pady=5)

result_label = tk.Label(root, text="Результат:")
result_label.pack(pady=10)

root.mainloop()
