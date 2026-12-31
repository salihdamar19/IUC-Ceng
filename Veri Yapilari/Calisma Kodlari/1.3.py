'''Görev 3: Student sınıfı

__init__(self, no, name): no, name ve boş bir grades listesi tutsun.
add_grade(self, grade): notu listeye ekler.
average(self): notların ortalamasını döndürür. Not yoksa 0 döndürsün.
Test:
s = Student(123, "Ada")
s.add_grade(80)
s.add_grade(90)
print(s.average())   # 85.0
print(Student(1, "Can").average())   # 0'''

class Student:
    def __init__ (self, no, name):
        self.no = no
        self.name = name
        self.grades = []
    
    def add_grade(self,grade):
        self.grades.append(grade)

    def average(self):
        sum = 0
        if not self.grades: return 0
        for grade in self.grades:
            sum += grade
        return sum/len(self.grades)


s = Student(123, "Ada")
s.add_grade(80)
s.add_grade(90)
print(s.average())
print(Student(1, "Can").average())