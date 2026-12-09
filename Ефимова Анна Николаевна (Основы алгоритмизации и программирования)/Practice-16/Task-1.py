
dirty_messages = input("Введите полученные шифровки: ").split(' ')

messages = set(dirty_messages)

sort_messages = sorted(messages)

print(f"Количество: {len(sort_messages)}")
print(f"Слова: {' '.join(sort_messages)}")