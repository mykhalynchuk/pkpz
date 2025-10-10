import tkinter as tk
from tkinter import messagebox
import re

def find_subtexts():
    global matches
    text = entry_text.get("1.0", tk.END)

    pattern = r"[+\-*/=%^]"
    matches = re.findall(pattern, text)
    if matches:
        output_label.config(text=f"Математичні знаки: {matches}\nКількість: {len(matches)}")
    else:
        output_label.config(text="Математичних знаків немає")

def delete_subtext():
    subtext = entry_delete.get()
    if not subtext:
        messagebox.showwarning("Поле пусте", "Введіть знак для видалення!")
        return
    text = entry_text.get("1.0", tk.END)
    new_text = text.replace(subtext, "")
    entry_text.delete("1.0", tk.END)
    entry_text.insert("1.0", new_text)
    find_subtexts()

def replace_subtext():
    old = entry_old.get()
    new = entry_new.get()
    if not old:
        messagebox.showwarning("Пусте поле", "Введіть знак для заміни!")
        return
    text = entry_text.get("1.0", tk.END)
    new_text = text.replace(old, new)
    entry_text.delete("1.0", tk.END)
    entry_text.insert("1.0", new_text)
    find_subtexts()


root = tk.Tk()
root.title("Математичні знаки у тексті")
root.geometry("500x450")
root.attributes('-topmost', True)


tk.Label(root, text="Введіть текст:").pack()
entry_text = tk.Text(root, height=7, width=60)
entry_text.pack(pady=5)


tk.Button(root, text="Знайти математичні знаки", command=find_subtexts).pack(pady=5)


output_label = tk.Label(root, text="Результат буде тут", fg="yellow", justify="left")
output_label.pack(pady=10)


tk.Label(root, text="Видалити знак:").pack()
entry_delete = tk.Entry(root, width=10)
entry_delete.pack()
tk.Button(root, text="Видалити", command=delete_subtext).pack(pady=5)


tk.Label(root, text="Замінити знак:").pack()
entry_old = tk.Entry(root, width=10)
entry_old.pack(pady=2)
entry_new = tk.Entry(root, width=10)
entry_new.pack(pady=2)
tk.Button(root, text="Замінити", command=replace_subtext).pack(pady=5)

root.mainloop()
