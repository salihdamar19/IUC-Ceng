'''
Görev 1: find_min_max(values)

values bir sayı listesi (boş olmayacak).
Hazır min() ve max() kullanma, döngüyle bul.
(en_küçük, en_büyük) şeklinde tuple döndür.
Test: find_min_max([4, 7, 2, 9, 5]) → (2, 9)
'''

def find_min_max(values):
    _max = _min = values[0];

    for value in values:
        if value < _min:
                _min = value

    for value in values:
        if value > _max:
                _max = value
    return (_min, _max)



values = [1,2,3,4,5,345,8,3,34,5674,234,457,525,457,456,99999]

print(find_min_max(values))


