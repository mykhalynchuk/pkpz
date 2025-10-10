import tkinter as tk
from tkinter import scrolledtext
from tkinter import messagebox


def create_tf1():

    lines = [
        "Hello123World",
        "Python456Programming",
        "AI2025isAwesome",
        "ChatGPT789Rocks!"
    ]
    with open("TF_1.txt", "w", encoding="utf-8") as f:
        for line in lines:
            f.write(line + "\n")
    messagebox.showinfo("Успіх", "TF_1.txt створено ")

def process_files():

    try:
        with open("TF_1.txt", "r", encoding="utf-8") as f:
            content = f.read()
    except FileNotFoundError:
        messagebox.showerror("Помилка", "Файл TF_1.txt не знайдено!")
        return


    filtered_content = ''.join([ch for ch in content if not ch.isdigit() and ch != '\n'])

    lines = [filtered_content[i:i+10] for i in range(0, len(filtered_content), 10)]

    with open("TF_2.txt", "w", encoding="utf-8") as f:
        for line in lines:
            f.write(line + "\n")

    messagebox.showinfo("Успіх", "TF_2.txt створено ")

def show_tf2():
    try:
        with open("TF_2.txt", "r", encoding="utf-8") as f:
            content = f.read()
    except FileNotFoundError:
        messagebox.showerror("Помилка", "Файл TF_2.txt не знайдено!")
        return

    text_area.delete(1.0, tk.END)

    for line in content.splitlines():
        text_area.insert(tk.END, line + "\n")

root = tk.Tk()
root.title("Обробка файлів TF_1 → TF_2")
root.geometry("500x400")

root.attributes('-topmost', True)
root.lift()
root.focus_force()


btn_create = tk.Button(root, text="Створити TF_1", command=create_tf1, width=20, bg="#4CAF50", fg="white")
btn_create.pack(pady=10)

btn_process = tk.Button(root, text="Обробити TF_1 → TF_2", command=process_files, width=20, bg="#2196F3", fg="white")
btn_process.pack(pady=10)

btn_show = tk.Button(root, text="Показати TF_2", command=show_tf2, width=20, bg="#f44336", fg="white")
btn_show.pack(pady=10)

text_area = scrolledtext.ScrolledText(root, width=60, height=10)
text_area.pack(pady=20)

root.mainloop()
