//Поле first – вещественное число; поле second –
//вещественное число, показатель степени.Реализовать метод power() –
//возведение числа first в степень second.
#include <iostream>
#include <cmath>
#include "Exponentiation.h"



int main()
{
    using namespace std;

    Exponentiation ex1 = Exponentiation(15.75, 133.1);
    cout << ex1.power();

}
