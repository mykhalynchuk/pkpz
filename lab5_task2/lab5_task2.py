import tkinter as tk
from tkinter import ttk, messagebox


class Transport:
    def __init__(self, name="Невідомо", speed=0, capacity=0):
        self.name = name
        self.speed = speed
        self.capacity = capacity

    def __del__(self):

        print("Лабораторна робота виконанна студентом 2 курсу Михалинчук Оксаною Олександрівною 😊❤️")

    def move(self):
        return f"{self.name} рухається зі швидкістю {self.speed} км/год."

    def show(self):
        return f"Назва: {self.name}\nШвидкість: {self.speed} км/год\nВмістимість: {self.capacity} осіб"


class Car(Transport):
    def __init__(self, name="Авто", speed=0, capacity=0, fuel_type="Бензин"):
        super().__init__(name, speed, capacity)
        self.fuel_type = fuel_type

    def move(self):
        return f"Автомобіль {self.name} їде дорогою зі швидкістю {self.speed} км/год."

    def show(self):
        return f"Автомобіль: {self.name}\nШвидкість: {self.speed}\nВмістимість: {self.capacity}\nТип палива: {self.fuel_type}"


class Train(Transport):
    def __init__(self, name="Поїзд", speed=0, capacity=0, wagons=0):
        super().__init__(name, speed, capacity)
        self.wagons = wagons

    def move(self):
        return f"Поїзд {self.name} рухається по рейках зі швидкістю {self.speed} км/год."

    def show(self):
        return f"Поїзд: {self.name}\nШвидкість: {self.speed}\nВмістимість: {self.capacity}\nВагонів: {self.wagons}"


class Express(Train):
    def __init__(self, name="Експрес", speed=0, capacity=0, wagons=0, route=""):
        super().__init__(name, speed, capacity, wagons)
        self.route = route

    def move(self):
        return f"Експрес {self.name} летить маршрутом {self.route} зі швидкістю {self.speed} км/год!"

    def show(self):
        return f"Експрес: {self.name}\nШвидкість: {self.speed}\nВмістимість: {self.capacity}\nВагонів: {self.wagons}\nМаршрут: {self.route}"



class App:
    def __init__(self, root):
        self.root = root
        self.root.title("Транспортна система")
        self.root.geometry("420x500")

        ttk.Label(root, text="Оберіть тип транспорту:").pack(pady=5)
        self.transport_type = ttk.Combobox(root, values=["Автомобіль", "Поїзд", "Експрес"])
        self.transport_type.pack(pady=5)
        self.transport_type.bind("<<ComboboxSelected>>", self.update_extra_label)


        self.name_entry = self.create_entry("Назва")
        self.speed_entry = self.create_entry("Швидкість (км/год)")
        self.capacity_entry = self.create_entry("Вмістимість")


        self.extra_label = ttk.Label(root, text="Додаткове поле:")
        self.extra_label.pack()
        self.extra_entry = ttk.Entry(root)
        self.extra_entry.pack(pady=3)

        ttk.Button(root, text="Показати інформацію", command=self.show_info).pack(pady=10)


        self.output = tk.Text(root, height=10, width=50)
        self.output.pack(pady=10)

    def create_entry(self, label_text):
        ttk.Label(self.root, text=label_text + ":").pack()
        entry = ttk.Entry(self.root)
        entry.pack(pady=3)
        return entry


    def update_extra_label(self, event=None):
        t_type = self.transport_type.get()
        if t_type == "Автомобіль":
            self.extra_label.config(text="Тип палива:")
        elif t_type == "Поїзд":
            self.extra_label.config(text="Кількість вагонів:")
        elif t_type == "Експрес":
            self.extra_label.config(text="Маршрут:")
        else:
            self.extra_label.config(text="Додаткове поле:")


    def show_info(self):
        t_type = self.transport_type.get()
        name = self.name_entry.get()
        speed = int(self.speed_entry.get() or 0)
        capacity = int(self.capacity_entry.get() or 0)
        extra = self.extra_entry.get()

        if not t_type:
            messagebox.showwarning("Помилка", "Будь ласка, оберіть тип транспорту!")
            return


        if t_type == "Автомобіль":
            obj = Car(name, speed, capacity, extra)
        elif t_type == "Поїзд":
            obj = Train(name, speed, capacity, int(extra or 0))
        elif t_type == "Експрес":
            obj = Express(name, speed, capacity, 10, extra)


        info = obj.move() + "\n\n" + obj.show()


        self.output.delete(1.0, tk.END)
        self.output.insert(tk.END, info)



root = tk.Tk()
app = App(root)
root.mainloop()
