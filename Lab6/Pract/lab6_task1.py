import tkinter as tk
from tkinter import messagebox
from abc import ABC, abstractmethod


class Person(ABC):
    @abstractmethod
    def get_info(self):
        pass

    @abstractmethod
    def calculate_salary(self):
        pass



class Enterprise(ABC):
    @abstractmethod
    def get_enterprise_info(self):
        pass

    @abstractmethod
    def get_position(self):
        pass



class Lawyer(Person, Enterprise):
    def __init__(self, name, age, company, experience):
        self.name = name
        self.age = age
        self.company = company
        self.experience = experience  # у роках

    def get_info(self):
        return f"Юрист: {self.name}, вік: {self.age}, досвід: {self.experience} років"

    def calculate_salary(self):
        base = 15000
        bonus = 1000 * self.experience
        return base + bonus

    def get_enterprise_info(self):
        return f"Працює у компанії: {self.company}"

    def get_position(self):
        return "Посада: Юрист"


    def defend_client(self):
        return f"{self.name} представляє інтереси клієнта в суді."



class Engineer(Person, Enterprise):
    def __init__(self, name, age, company, projects):
        self.name = name
        self.age = age
        self.company = company
        self.projects = projects

    def get_info(self):
        return f"Інженер: {self.name}, вік: {self.age}, проєктів: {self.projects}"

    def calculate_salary(self):
        base = 18000
        bonus = 800 * self.projects
        return base + bonus

    def get_enterprise_info(self):
        return f"Працює у компанії: {self.company}"

    def get_position(self):
        return "Посада: Інженер"


    def design_project(self):
        return f"{self.name} працює над новим технічним проєктом."



class App:
    def __init__(self, root):
        self.root = root
        self.root.title("Ієрархія класів: Персона / Підприємство")
        self.root.geometry("450x400")
        self.root.resizable(False, False)

        # Поля введення
        tk.Label(root, text="Ім'я:").pack()
        self.name_entry = tk.Entry(root)
        self.name_entry.pack()

        tk.Label(root, text="Вік:").pack()
        self.age_entry = tk.Entry(root)
        self.age_entry.pack()

        tk.Label(root, text="Компанія:").pack()
        self.company_entry = tk.Entry(root)
        self.company_entry.pack()

        tk.Label(root, text="Кількість проєктів:").pack()
        self.param_entry = tk.Entry(root)
        self.param_entry.pack()


        self.type_var = tk.StringVar(value="Lawyer")
        tk.Radiobutton(root, text="Юрист", variable=self.type_var, value="Lawyer").pack()
        tk.Radiobutton(root, text="Інженер", variable=self.type_var, value="Engineer").pack()


        tk.Button(root, text="Створити об'єкт", command=self.create_object).pack(pady=10)


        self.output = tk.Text(root, height=10, width=55)
        self.output.pack(pady=5)

    def create_object(self):
        name = self.name_entry.get()
        age = self.age_entry.get()
        company = self.company_entry.get()
        param = self.param_entry.get()

        if not (name and age and company and param):
            messagebox.showwarning("Помилка", "Будь ласка, заповніть усі поля.")
            return

        try:
            age = int(age)
            param = int(param)
        except ValueError:
            messagebox.showwarning("Помилка", "Вік та параметр повинні бути числами.")
            return

        # Створюємо об'єкт
        if self.type_var.get() == "Lawyer":
            person = Lawyer(name, age, company, param)
            special_action = person.defend_client()
        else:
            person = Engineer(name, age, company, param)
            special_action = person.design_project()


        info = (
            f"{person.get_info()}\n"
            f"{person.get_enterprise_info()}\n"
            f"{person.get_position()}\n"
            f"Зарплата: {person.calculate_salary()} грн\n"
            f"Дія: {special_action}\n"
            "---------------------------------------------\n"
        )
        self.output.insert(tk.END, info)
        self.output.see(tk.END)



if __name__ == "__main__":
    root = tk.Tk()
    app = App(root)
    root.mainloop()
