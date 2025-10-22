import tkinter as tk
from tkinter import messagebox


class Taburetka:
    def __init__(self, h, yakist, kolir):
        self.h = h
        self.yakist = yakist.lower()
        self.kolir = kolir

    def kilkist_derevyny(self):
        if self.yakist == "низька":
            return 4 * self.h + 12
        elif self.yakist in ["середня", "висока"]:
            return 5 * self.h + 14
        else:
            return 0

    def vartist(self):
        d = self.kilkist_derevyny()
        if self.yakist == "низька":
            return d * 2
        elif self.yakist == "середня":
            return d * 3
        elif self.yakist == "висока":
            return d * 4
        else:
            return 0

    def informatsiya(self):
        return (f"Табуретка:\n"
                f"Висота: {self.h} см\n"
                f"Якість: {self.yakist}\n"
                f"Колір: {self.kolir}\n"
                f"Кількість деревини: {self.kilkist_derevyny():.2f}\n"
                f"Вартість: {self.vartist():.2f}\n")



class Stilets(Taburetka):
    def __init__(self, h, yakist, kolir, h2):
        super().__init__(h, yakist, kolir)
        self.h2 = h2

    def kilkist_derevyny(self):
        d = super().kilkist_derevyny()
        return d + 2 * self.h2 + 5

    def vartist(self):
        d = self.kilkist_derevyny()
        if self.yakist == "висока":
            return d * 4.5
        else:
            return super().vartist()

    def informatsiya(self):
        return (f"Стілець:\n"
                f"Висота: {self.h} см\n"
                f"Висота спинки: {self.h2} см\n"
                f"Якість: {self.yakist}\n"
                f"Колір: {self.kolir}\n"
                f"Кількість деревини: {self.kilkist_derevyny():.2f}\n"
                f"Вартість: {self.vartist():.2f}\n")



class Stil(Taburetka):
    def __init__(self, h, yakist, kolir, h3):
        super().__init__(h, yakist, kolir)
        self.h3 = h3

    def kilkist_derevyny(self):
        d = super().kilkist_derevyny()
        return 3 * d + 2 * self.h3

    def vartist(self):
        d = self.kilkist_derevyny()
        if self.yakist == "висока":
            return d * 10
        else:
            return super().vartist()

    def informatsiya(self):
        return (f"Стіл:\n"
                f"Висота: {self.h} см\n"
                f"Ширина столу: {self.h3} см\n"
                f"Якість: {self.yakist}\n"
                f"Колір: {self.kolir}\n"
                f"Кількість деревини: {self.kilkist_derevyny():.2f}\n"
                f"Вартість: {self.vartist():.2f}\n")



def pokaz_info():
    try:
        h = float(entry_h.get())
        yakist = entry_yakist.get()
        kolir = entry_kolir.get()
        h2 = float(entry_h2.get())
        h3 = float(entry_h3.get())

        t = Taburetka(h, yakist, kolir)
        s = Stilets(h, yakist, kolir, h2)
        st = Stil(h, yakist, kolir, h3)

        result_text = t.informatsiya() + "\n" + s.informatsiya() + "\n" + st.informatsiya()
        text_output.delete("1.0", tk.END)
        text_output.insert(tk.END, result_text)

    except ValueError:
        messagebox.showerror("Помилка", "Введіть коректні числові значення!")



root = tk.Tk()
root.title("Меблі: Табуретка, Стілець, Стіл")
root.geometry("520x620")
root.configure(bg="#1e1e1e")

label_color = "#ffffff"
entry_bg = "#2d2d2d"
entry_fg = "#ffffff"
button_bg = "#3a6ea5"
button_hover = "#2b5d8a"
text_bg = "#121212"
text_fg = "#e0e0e0"

def on_enter(e):
    e.widget.config(bg=button_hover)

def on_leave(e):
    e.widget.config(bg=button_bg)


def make_label(text):
    lbl = tk.Label(root, text=text, bg="#1e1e1e", fg=label_color, font=("Arial", 11))
    lbl.pack(pady=(5, 0))
    return lbl

def make_entry():
    ent = tk.Entry(root, bg=entry_bg, fg=entry_fg, insertbackground="white", width=25)
    ent.pack(pady=3)
    return ent

make_label("Висота (h):")
entry_h = make_entry()

make_label("Якість (низька / середня / висока):")
entry_yakist = make_entry()

make_label("Колір деревини:")
entry_kolir = make_entry()

make_label("Висота спинки (h2):")
entry_h2 = make_entry()

make_label("Ширина столу (h3):")
entry_h3 = make_entry()


btn = tk.Button(root, text="Показати інформацію", command=pokaz_info,
                bg=button_bg, fg="white", font=("Arial", 11, "bold"), relief="flat", padx=10, pady=5)
btn.pack(pady=15)
btn.bind("<Enter>", on_enter)
btn.bind("<Leave>", on_leave)


text_output = tk.Text(root, height=18, width=60, bg=text_bg, fg=text_fg, insertbackground="white",
                      font=("Consolas", 10), relief="flat", wrap="word")
text_output.pack(pady=10)

root.mainloop()
