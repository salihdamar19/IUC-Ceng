'''Görev: LinkedList sınıfı (Python)

Node sınıfı: data ve next (başta None).

LinkedList içinde head = None ve şu metotlar:

printList(): elemanları 10 -> 20 -> 40 biçiminde yazdırsın.
insertFirst(data), insertLast(data)
insertAtIndex(idx, data): idx listeden büyükse sona eklesin.
insertSorted(data): liste küçükten büyüğe sıralı varsayılır, sırayı bozmadan ekler.
removeFirst(), removeLast(): liste boşsa hata vermesin.
removeValue(value): ilk eşleşen değeri siler, yoksa bir şey yapmasın.
length(): eleman sayısı.'''

class LinkedList:
    def __init__(self):
        self.head = None
        
    def printList(self):
        current = self.head
        while current != None:
            print(current.data)
            if current.next != None: print(" -> ")            
            current = current.next

    def insertFirst(self, node):
        if self.head == None: self.head = node
        node.next = self.head
        self.head = node

    def insertLast(self, node):
        current = self.head
        if current == None:
            self.head = node
            return

        while current.next != None:
            current = current.next
        current.next = node

    def insertAtIndex(self, idx, node):
        current = self.head
        count = 1
        while current != None:
            count += 1
            if count == idx:
                node.next = current.next
                current.next = node
                break

    def insertSorted(self, node):
        current = self.head
        while current != None:
            if(current.next.data >= node.data):
                node.next = current.next
                current.next = node
                break

    def removeFirst(self):
        if(self.head != None):
            self.head = self.head.next

    def removeLast(self):
        current = self.head
        while current.next.next != None:
            current = current.next
        current.next = None

    def removeValue(self, value):
        current = self.head
        while current.next != None:
            if current.next.data == value:
                if current.next.next.data != None:
                    current.next = current.next.next
                else:
                    current.next = None
            current = current.next

    def length(self):
        len = 0
        current = self.head
        while current != None:
            len += 1
            current = current.next
        return len



class Node:
    def __init__(self, data):
        self.data = data
        self.next = None

l = LinkedList()
l.insertLast(Node(20)); l.insertFirst(Node(10)); l.insertLast(Node(40))
l.insertAtIndex(2, Node(30))    # 10 -> 20 -> 30 -> 40
l.insertSorted(Node(25))        # 10 -> 20 -> 25 -> 30 -> 40
l.removeValue(Node(20))         # 10 -> 25 -> 30 -> 40
l.removeLast()            # 10 -> 25 -> 30
l.removeFirst()           # 25 -> 30
print(l.length())         # 2