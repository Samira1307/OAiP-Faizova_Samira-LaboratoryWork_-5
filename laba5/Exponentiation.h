#include <iostream>
#include <cmath>

using namespace std;
class Exponentiation
{
    private:
        long double first;
        long double second;

    public:
        Exponentiation(long double first = 0.00, long double second = 0.00) {
            this->first = first;
            this->second = second;
        }

        double power() const {
            cout << pow(first, second);

        }

};

