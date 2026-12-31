'''Görev 2: count_words(text)

Metni boşluklara göre kelimelere ayır, hepsini küçük harfe çevir.
Her kelimenin kaç kez geçtiğini dict olarak döndür ({kelime: adet}).
Test: count_words("Ada ada Can") → {'ada': 2, 'can': 1}'''

def count_words(text):
    text = text.lower()
    text = text.split()
    word_dict = {}

    for word in text:
        word_count = 0
        for search_word in text:
            if search_word == word:
                word_count += 1
        word_dict[word] = word_count
    return word_dict

print(count_words("Ada ada Can"))
