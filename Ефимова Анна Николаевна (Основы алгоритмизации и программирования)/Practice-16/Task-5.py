CIA_agents = set(input('агенты ЦРУ: ').split(' '))
MI6_agents = set(input('агенты МИ-6: ').split(' '))
KGB_agents = set(input('агенты КГБ: ').split(' '))

double_agents = set()

for i in CIA_agents:
    if i in MI6_agents:
        if not i in KGB_agents:
            double_agents.add(i)
sort_double_agents = sorted(double_agents)
print(*sort_double_agents, sep=' ')