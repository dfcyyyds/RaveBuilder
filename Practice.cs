using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

#pragma warning disable CS0168 // 声明了变量，但从未使用过
#pragma warning disable CS0659 // 类型重写 Object.Equals(object o)，但不重写 Object.GetHashCode()
#pragma warning disable CS0660 // 类型定义运算符 == 或运算符 !=，但不重写 Object.Equals(object o)
#pragma warning disable CS0661 // 类型定义运算符 == 或运算符 !=，但不重写 Object.GetHashCode()
#pragma warning disable CS0219 // 变量已被赋值，但从未使用过它的值
#pragma warning disable CS0414 //

namespace Practice
{
    public class Program
    {

        #region 枚举练习题
        enum QQStatus
        {
            Offline = 0,
            Online = 1,
            Busy = 2,
            Away = 3,
            Invisible = 4
        }

        enum coffee
        {
            中杯 = 35,
            大杯 = 40,
            超大杯 = 43
        }

        enum Gender
        {
            Male = 1,
            Female = 2
        }

        enum Profession
        {
            // 战士
            soldier = 1,
            // 猎人
            hunter = 2,
            // 法师
            mage = 3,
        }

        static void ChooseGenderAndProfession()
        {
            Gender gender = Gender.Male;
            Profession profession = Profession.soldier;
            try
            {
                Console.WriteLine("请选择性别:");
                Console.WriteLine("1. 男 (攻击力 +  50； 防御力 + 100)");
                Console.WriteLine("2. 女 (攻击力 +  150； 防御力 + 20)");
                int genderInput = int.Parse(Console.ReadLine());
                gender = (Gender)genderInput;
            }
            catch (Exception e)
            {
                Console.WriteLine("请输入正确的数字");
            }
            try
            {
                Console.WriteLine("请选择职业:");
                Console.WriteLine("1. 战士 (攻击力 + 20； 防御力 + 100； 技能：冲锋)");
                Console.WriteLine("2. 猎人 (攻击力 + 120； 防御力 + 30； 技能：假死)");
                Console.WriteLine("3. 法师 (攻击力 + 200； 防御力 + 10； 技能：奥术冲击)");
                int professionInput = int.Parse(Console.ReadLine());
                profession = (Profession)professionInput;
            }
            catch (Exception e)
            {
                Console.WriteLine("请输入正确的数字");
            }
            int attack = 0;
            int defense = 0;
            switch (gender)
            {
                case Gender.Male:
                    attack += 50;
                    defense += 100;
                    break;
                case Gender.Female:
                    attack += 150;
                    defense += 20;
                    break;
            }
            switch (profession)
            {
                case Profession.soldier:
                    attack += 20;
                    defense += 100;
                    break;
                case Profession.hunter:
                    attack += 120;
                    defense += 30;
                    break;
                case Profession.mage:
                    attack += 200;
                    defense += 10;
                    break;
            }
            string skill = "";
            switch (profession)
            {
                case Profession.soldier:
                    skill = "冲锋";
                    break;
                case Profession.hunter:
                    skill = "假死";
                    break;
                case Profession.mage:
                    skill = "奥术冲击";
                    break;
            }
            Console.WriteLine("你选择了" + gender + " " + profession +
            " (攻击力: " + attack + "； 防御力: " + defense + "； 技能：" + skill + ")");
        }

        static void ChooseStatus(int status)
        {
            QQStatus qqStatus = QQStatus.Offline;
            try
            {
                qqStatus = (QQStatus)status;
            }
            catch (Exception e)
            {
                Console.WriteLine("请输入正确的数字");
            }
            Console.WriteLine("Your QQ status is: " + qqStatus);
        }

        static void ChooseCoffee()
        {
            Console.WriteLine("请选择您要购买的咖啡:");
            Console.WriteLine("1. 中杯 --- 35元");
            Console.WriteLine("2. 大杯 --- 40元");
            Console.WriteLine("3. 超大杯 --- 43元");
            int i = int.Parse(Console.ReadLine());
            switch (i)
            {
                case 1:
                    Console.WriteLine("您选择了中杯咖啡, 价格是: " + (int)coffee.中杯 + "元");
                    break;
                case 2:
                    Console.WriteLine("您选择了大杯咖啡, 价格是: " + (int)coffee.大杯 + "元");
                    break;
                case 3:
                    Console.WriteLine("您选择了超大杯咖啡, 价格是: " + (int)coffee.超大杯 + "元");
                    break;
                default:
                    Console.WriteLine("选择无效");
                    break;
            }
        }
        #endregion

        #region 一维数组练习题
        static void Task1()
        {
            int[] arr1 = new int[100];
            for (int i = 0; i < arr1.Length; i++)
            {
                arr1[i] = i;
            }

            int[] arr2 = new int[100];
            for (int i = 0; i < arr2.Length; i++)
            {
                arr2[i] = arr1[i] * 2;
            }

            Random random = new Random();
            int[] arr3 = new int[10];
            for (int i = 0; i < arr3.Length; i++)
            {
                arr3[i] = random.Next(0, 100);
            }
        }

        static void Swap(int[] arr)
        {
            int start = 0;
            int end = arr.Length - 1;
            while (start < end)
            {
                int temp = arr[start];
                arr[start] = arr[end];
                arr[end] = temp;
                start++;
                end--;
            }
        }

        #endregion 

        #region 二维数组练习题

        static void Show2dArray(int[,] arr)
        {
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    Console.Write(arr[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

        static void SetOnes(int[,] arr)
        {
            int[] rows = new int[arr.GetLength(0)];
            int[] cols = new int[arr.GetLength(1)];
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    if (arr[i, j] == 1)
                    {
                        rows[i] = 1;
                        cols[j] = 1;
                    }
                }
            }
            for (int i = 0; i < rows.Length; i++)
            {
                for (int j = 0; j < cols.Length; j++)
                {
                    if (rows[i] == 1 || cols[j] == 1)
                    {
                        arr[i, j] = 1;
                    }
                }
            }
        }

        static void Task2()
        {
            int[,] arr1 = new int[100, 100];
            for (int i = 0; i < arr1.GetLength(0); i++)
            {
                for (int j = 0; j < arr1.GetLength(1); j++)
                {
                    arr1[i, j] = 100 * i + j + 1;
                }
            }
            Show2dArray(arr1);
            Console.WriteLine();

            int[,] arr2 = new int[4, 4];
            Random random = new Random();
            for (int i = 0; i < arr2.GetLength(0); i++)
            {
                for (int j = 0; j < arr2.GetLength(1); j++)
                {
                    arr2[i, j] = random.Next(0, 100);
                }
            }
            for (int i = 0; i < arr2.GetLength(0) - 1; i++)
            {
                for (int j = i + 1; j < arr2.GetLength(1); j++)
                {
                    arr2[i, j] = 0;
                }
            }
            Console.WriteLine("arr2:");
            Show2dArray(arr2);
            Console.WriteLine();

            int[,] arr3 = new int[3, 3];
            int sum = 0;
            for (int i = 0; i < arr3.GetLength(0); i++)
            {
                for (int j = 0; j < arr3.GetLength(1); j++)
                {
                    arr3[i, j] = random.Next(0, 10);
                }
            }
            for (int i = 0; i < arr3.GetLength(0); i++)
            {
                sum += arr3[i, i];
            }
            Show2dArray(arr3);
            Console.WriteLine("主对角线元素之和为: " + sum);
            Console.WriteLine();

            int[,] arr4 = new int[5, 5];
            for (int i = 0; i < arr4.GetLength(0); i++)
            {
                for (int j = 0; j < arr4.GetLength(1); j++)
                {
                    arr4[i, j] = random.Next(0, 500);
                }
            }
            int max = arr4[0, 0];
            int maxRow = 0;
            int maxCol = 0;
            for (int i = 0; i < arr4.GetLength(0); i++)
            {
                for (int j = 0; j < arr4.GetLength(1); j++)
                {
                    if (arr4[i, j] > max)
                    {
                        max = arr4[i, j];
                        maxRow = i;
                        maxCol = j;
                    }
                }
            }
            Console.WriteLine("最大值为: " + max);
            Console.WriteLine("最大值所在行: " + maxRow);
            Console.WriteLine("最大值所在列: " + maxCol);
            Console.WriteLine();

            int[,] arr5 = new int[5, 5] {   { 0,0,0,0,0},
                                            { 0,0,0,0,0},
                                            { 0,1,0,0,0},
                                            { 0,0,1,1,0},
                                            { 0,0,0,0,0} };
            SetOnes(arr5);
            Show2dArray(arr5);
            Console.WriteLine();
        }
        #endregion

        #region ref 和 out 练习题
        static bool Login(string username, string password, out string LoginMessage)
        {
            string truePassword = "123456";
            string trueUsername = "admin";
            if (username == trueUsername && password == truePassword)
            {
                LoginMessage = "登录成功";
                return true;
            }
            else
            {
                if (username != trueUsername)
                {
                    LoginMessage = "用户名错误";
                }
                else
                {
                    LoginMessage = "密码错误";
                }
                return false;
            }
        }
        #endregion

        #region 可变长参数练习题
        static float[] SumAndAverage(params int[] numbers)
        {
            if (numbers.Length == 0)
            {
                Console.WriteLine("<SumAndAverage>: 没有传入任何数字");
                return new float[] { 0.0f, 0.0f };
            }
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return new float[] { (float)sum, (float)sum / numbers.Length };
        }
        #endregion

        #region 成员属性练习题
        enum Genders { 男, 女 };
        class Student
        {
            string _name;
            int _age;
            Genders _gender;
            float _csharpScore;
            float _unityScore;
            public string name
            {
                get
                {
                    return _name;
                }
                set
                {
                    _name = value;
                }
            }
            public int age
            {
                get
                {
                    return _age;
                }
                set
                {
                    if (value >= 0 && value <= 150)
                    {
                        _age = value;
                    }
                    else
                    {
                        Console.WriteLine("<Student.age>: 年龄输入不合法(0~150)");
                        _age = 0;
                    }
                }
            }
            public Genders gender
            {
                get
                {
                    return _gender;
                }
                set
                {
                    if (value == Genders.男 || value == Genders.女)
                    {
                        _gender = value;
                    }
                    else
                    {
                        Console.WriteLine("<Student.gender>: 性别输入不合法(男/女)");
                        _gender = Genders.男;
                    }
                }
            }
            public float csharpScore
            {
                get
                {
                    return _csharpScore;
                }
                set
                {
                    if (value >= 0 && value <= 100)
                    {
                        _csharpScore = value;
                    }
                    else
                    {
                        Console.WriteLine("<Student.csharpScore>: C#成绩输入不合法(0~100)");
                        _csharpScore = 0;
                    }
                }
            }
            public float unityScore
            {
                get
                {
                    return _unityScore;
                }
                set
                {
                    if (value >= 0 && value <= 100)
                    {
                        _unityScore = value;
                    }
                    else
                    {
                        Console.WriteLine("<Student.unityScore>: Unity成绩输入不合法(0~100)");
                        _unityScore = 0;
                    }
                }
            }
            public Student()
            {
                _name = "";
                _age = 0;
                _gender = Genders.男;
                _csharpScore = 0;
                _unityScore = 0;
            }
            public void Hello()
            {
                Console.WriteLine($"你好，我叫{_name}，我今年{_age}岁了，我是个{_gender}生，我的C#成绩是{_csharpScore}分，Unity成绩是{_unityScore}分。");
            }
        }
        #endregion

        #region 索引器练习题
        class Vector
        {
            private int[] arr;
            public int this[int index]
            {
                get
                {
                    if (arr == null)
                    {
                        Console.WriteLine("<vector>: 数组为空");
                        return 0;
                    }
                    if (index < 0 || index >= arr.Length)
                    {
                        Console.WriteLine("<vector>: 索引越界");
                        return 0;
                    }
                    return arr[index];
                }
                set
                {
                    if (arr == null)
                    {
                        Console.WriteLine("<vector>: 数组为空");
                        return;
                    }
                    if (index < 0 || index >= arr.Length)
                    {
                        Console.WriteLine("<vector>: 索引越界");
                        return;
                    }
                    arr[index] = value;
                }
            }
            public Vector() { }
            /// <summary>
            /// 初始化size长度的数组
            /// </summary>
            /// <param name="size">数组长度</param>
            public Vector(int size)
            {
                arr = new int[size];
            }
            /// <summary>
            /// 初始化size长度的数组，并赋初值
            /// </summary>
            /// <param name="size">数组长度</param>
            /// <param name="value">初始值</param>
            public Vector(int size, int value)
            {
                arr = new int[size];
                for (int i = 0; i < arr.Length; i++)
                {
                    arr[i] = value;
                }
            }
            /// <summary>
            /// 在index后位置插入一个元素
            /// </summary>
            /// <param name="index">索引</param>
            /// <param name="value">值</param>
            public void Add(int index, int value)
            {
                if (index < 0 || index > arr.Length)
                {
                    Console.WriteLine("<vector.Add>: 索引越界");
                    return;
                }
                int[] newArr = new int[arr.Length + 1];
                for (int i = 0; i < index; i++)
                {
                    newArr[i] = arr[i];
                }
                newArr[index] = value;
                for (int i = index; i < arr.Length; i++)
                {
                    newArr[i + 1] = arr[i];
                }
                arr = newArr;
            }
            /// <summary>
            /// 删除索引为index的元素，并通过out参数返回被删除的值
            /// </summary>
            /// <param name="index">索引</param>
            /// <param name="deletedValue">被删除的值</param>
            public void Delete(int index, out int deletedValue)
            {
                if (index < 0 || index >= arr.Length)
                {
                    Console.WriteLine("<Vector.Delete>: 索引越界");
                    deletedValue = -1;
                    return;
                }
                deletedValue = arr[index];
                int[] newArr = new int[arr.Length - 1];
                for (int i = 0; i < index; i++)
                {
                    newArr[i] = arr[i];
                }
                for (int i = index; i < newArr.Length; i++)
                {
                    newArr[i] = arr[i + 1];
                }
                arr = newArr;
                return;
            }
        }
        #endregion

        #region 静态成员练习题
        class Tool
        {
            private static Tool _instance;

            public static Tool Instance
            {
                get
                {
                    if (_instance == null)
                    {
                        _instance = new Tool();
                    }
                    return _instance;
                }
            }

            private Tool() { }

            public void ShowMessage(string message)
            {
                Console.WriteLine("Tool Message: " + message);
            }
        }
        #endregion

        #region 拓展方法练习题
        public class Player
        {
            private string _name;
            public int _health;
            private int _attack;
            private int _defense;
            public string name
            {
                get { return _name; }
            }
            public int health
            {
                get { return _health; }
            }
            public int attack
            {
                get { return _attack; }
            }
            public int defense
            {
                get { return _defense; }
            }
            public Player(string name, int health, int attack, int defense)
            {
                _name = name;
                _health = health;
                _attack = attack;
                _defense = defense;
            }
            public void Attack()
            {
                Console.WriteLine($"{_name} 发起了攻击，攻击力为 {_attack}。");
            }
            public void BeingAttacked(int damage)
            {
                int actualDamage = damage - _defense;
                if (actualDamage < 0) actualDamage = 0;
                _health -= actualDamage;
                if (_health < 0) _health = 0;
                Console.WriteLine($"{_name} 受到攻击，损失了 {actualDamage} 点生命值，当前生命值为 {_health}。");
            }
            public void Move()
            {
                Console.WriteLine($"{_name} 移动了一段距离。");
            }

        }

        #endregion

        #region 运算符重载练习题
        class Position
        {
            public int x;
            public int y;
            public Position(int x, int y)
            {
                this.x = x;
                this.y = y;
            }

            public override bool Equals(object obj)
            {
                return (obj is Position) && x == ((Position)obj).x && y == ((Position)obj).y;
            }

            public static bool operator ==(Position p1, Position p2)
            {
                return (p1.x == p2.x && p1.y == p2.y);
            }

            public static bool operator !=(Position p1, Position p2)
            {
                return !(p1 == p2);
            }
        }

        class Vector3
        {
            public int x;
            public int y;
            public int z;

            public Vector3(int x, int y, int z)
            {
                this.x = x;
                this.y = y;
                this.z = z;
            }

            public static Vector3 operator +(Vector3 v1, Vector3 v2)
            {
                return new Vector3(v1.x + v2.x, v1.y + v2.y, v1.z + v2.z);
            }

            public static Vector3 operator -(Vector3 v1, Vector3 v2)
            {
                return new Vector3(v1.x - v2.x, v1.y - v2.y, v1.z - v2.z);
            }

            public static Vector3 operator *(Vector3 v1, int scalar)
            {
                return new Vector3(v1.x * scalar, v1.y * scalar, v1.z * scalar);
            }
        }
        #endregion

        #region 继承练习题
        class Person
        {
            private string _name;
            private int _age;
            public string name
            {
                get { return _name; }
            }
            public int age
            {
                get { return _age; }
            }
            public Person() { }
            public Person(string name, int age)
            {
                _name = name;
                _age = age;
            }
            public void Speak()
            {
                Console.WriteLine($"大家好，我叫{_name}，我今年{_age}岁");
            }
        }

        class Solder1 : Person
        {
            private int _health;
            private int _attack;
            public int health
            {
                get { return _health; }
            }
            public int attack
            {
                get { return _attack; }
            }
            public Solder1(string name, int age, int health, int attack) : base(name, age)
            {
                _health = health;
                _attack = attack;
            }
            public void Attack()
            {
                Console.WriteLine($"{name} 发起了攻击，攻击力为 {attack}。");
            }
        }
        #endregion

        #region 里氏替换原则练习题
        class Monster
        {
            private string _name;
            private int _attack;
            public int attack
            {
                get { return _attack; }
            }
            public string name
            {
                get { return _name; }
            }
            public Monster() { }
            public Monster(int attack)
            {
                _attack = attack;
            }
            public Monster(string name) : this(0)
            {
                _name = name;
            }
            public Monster(int attack, string name)
            {
                _attack = attack;
                _name = name;
            }
            public override string ToString()
            {
                return _name;
            }
        }
        class Boss : Monster
        {
            public Boss()
            {

            }
            public Boss(int attack, string name) : base(attack, name)
            {

            }
            public void BigSkill()
            {
                Console.WriteLine($"Boss发起了技能攻击，攻击力为 {attack}。");
            }
        }
        class NPC : Monster
        {
            public NPC()
            {

            }
            public NPC(string name) : base(10, name)
            {

            }
            public NPC(int attack, string name) : base(attack, name)
            {

            }
            public void Talk()
            {
                Console.WriteLine("NPC和你打招呼。");
            }
        }

        enum AttackType { CloseFight = 1, DistanceFight = 2 };
        class Weapon
        {
            public AttackType attackType;
            public Weapon() { }
            public Weapon(AttackType attackType)
            {
                this.attackType = attackType;
            }
        }

        class SubMachineGun : Weapon
        {
            public SubMachineGun()
            {
                attackType = AttackType.DistanceFight;
            }
            public void SubMachineGunShoot()
            {
                Console.WriteLine("冲锋枪开火");
            }
        }
        class ShotGun : Weapon
        {
            public ShotGun()
            {
                attackType = AttackType.DistanceFight;
            }
            public void ShotGunShoot()
            {
                Console.WriteLine("散弹枪开火");
            }
        }
        class Dagger : Weapon
        {
            public Dagger()
            {
                attackType = AttackType.CloseFight;
            }
            public void DaggerAttack()
            {
                Console.WriteLine("匕首攻击");
            }
        }

        class FpsPlayer
        {
            public Weapon weapon;
            public FpsPlayer(Weapon weapon)
            {
                this.weapon = weapon;
            }
            public void Attack()
            {
                if (weapon.attackType == AttackType.CloseFight)
                {
                    if (weapon is Dagger)
                    {
                        (weapon as Dagger).DaggerAttack();
                    }
                }
                else if (weapon.attackType == AttackType.DistanceFight)
                {
                    if (weapon is SubMachineGun)
                    {
                        (weapon as SubMachineGun).SubMachineGunShoot();
                    }
                    else if (weapon is ShotGun)
                    {
                        (weapon as ShotGun).ShotGunShoot();
                    }
                }
            }
        }
        #endregion

        #region 多态vob练习题
        class Duck
        {
            public Duck() { }
            public virtual void Speak()
            {
                Console.WriteLine("请输入文本");
            }
        }

        class TrueDuck : Duck
        {
            public TrueDuck() { }
            public override void Speak()
            {
                Console.WriteLine("噶嘎嘎");
            }
        }

        class WoodDuck : Duck
        {
            public WoodDuck() { }
            public override void Speak()
            {
                Console.WriteLine("吱吱吱");
            }
        }

        class RubberDuck : Duck
        {
            public RubberDuck() { }
            public override void Speak()
            {
                Console.WriteLine("唧唧唧");
            }
        }
        #endregion

        #region 抽象类和抽象函数练习题
        abstract class Animal
        {
            public abstract void Speak();
        }

        class Dog : Animal
        {
            public override void Speak()
            {
                Console.WriteLine("汪汪汪");
            }
        }

        class Cat : Animal
        {
            public override void Speak()
            {
                Console.WriteLine("喵喵喵");
            }
        }
        #endregion

        #region 接口练习题
        interface IRegister
        {
            void Register();
        }

        class Person3 : IRegister
        {
            public void Register()
            {
                Console.WriteLine("到派出所登记");
            }
        }

        class Car2 : IRegister
        {
            public void Register()
            {
                Console.WriteLine("到车管所登记");
            }
        }

        class House : IRegister
        {
            public void Register()
            {
                Console.WriteLine("到房产局登记");
            }
        }

        interface IWalk
        {
            void Walk();
        }

        interface IFly
        {
            void Fly();
        }

        interface ISwim
        {
            void Swim();
        }

        class Sparrow : IWalk, IFly
        {
            public void Walk()
            {
                Console.WriteLine("麻雀在地上走");
            }

            public void Fly()
            {
                Console.WriteLine("麻雀在天空飞");
            }
        }

        class Ostrich : IWalk
        {
            public void Walk()
            {
                Console.WriteLine("鸵鸟在地上走");
            }
        }

        class Penguin : IWalk, ISwim
        {
            public void Walk()
            {
                Console.WriteLine("企鹅在地上走");
            }

            public void Swim()
            {
                Console.WriteLine("企鹅在水中游");
            }
        }

        class Parrot : IWalk, IFly
        {
            public void Walk()
            {
                Console.WriteLine("鹦鹉在地上走");
            }

            public void Fly()
            {
                Console.WriteLine("鹦鹉在天空飞");
            }
        }

        class Helicopter : IFly
        {
            public void Fly()
            {
                Console.WriteLine("直升机在天空飞");
            }
        }

        class Swan : IFly, IWalk, ISwim
        {
            public void Fly()
            {
                Console.WriteLine("天鹅在天空飞");
            }

            public void Walk()
            {
                Console.WriteLine("天鹅在地上走");
            }

            public void Swim()
            {
                Console.WriteLine("天鹅在水中游");
            }
        }

        #endregion

        #region 万物之父方法练习题
        class Player4
        {
            private string name;
            private int health;
            private int attack;
            private int defense;
            private float DodgeRate;
            public Player4() { }
            public Player4(string name, int health, int attack, int defense)
            {
                this.name = name;
                this.health = health;
                this.attack = attack;
                this.defense = defense;
                this.DodgeRate = 0.1f;
            }
            public override string ToString()
            {
                return $"玩家信息 -- 名字: {name}, 生命值: {health}, 攻击力: {attack}, 防御力: {defense}, 闪避率: {DodgeRate}";
            }
        }


        #endregion

        #region ArrayList练习题
        class Item
        {
            private string _itemName;
            private int _itemPrice;
            public string itemName
            {
                get { return _itemName; }
                set { _itemName = value; }
            }
            public int itemPrice
            {
                get { return _itemPrice; }
            }
            public Item(string itemName, int itemPrice)
            {
                this._itemName = itemName;
                this._itemPrice = itemPrice;
            }
        }

        class Package
        {
            private ArrayList items;
            private int money;

            public Package()
            {
                this.items = new ArrayList();
                this.money = 0;
            }

            public Package(int money) : this()
            {
                if (money < 0)
                {
                    Console.WriteLine("<Package>: 金钱不能为负数，已设置为0");
                    money = 0;
                }
                else
                {
                    this.money = money;
                }

            }

            public void Add(object[] items)
            {
                foreach (object item in items)
                {
                    Add(item);
                }
            }

            public void Add(object item)
            {
                if (item is Item)
                {
                    if (this.money >= (item as Item).itemPrice)
                    {
                        this.items.Add(item as Item);
                        this.money -= (item as Item).itemPrice;
                        Console.WriteLine($"<Package.Add>: {(item as Item).itemName} 添加成功");
                        Console.WriteLine($"当前余额为：{money}");
                    }
                    else
                    {
                        Console.WriteLine($"<Package.Add>: 金钱不足，无法添加物品: {(item as Item).itemName}");
                    }
                }
                else
                {
                    Console.WriteLine($"<Package.Add>: 无法添加物品: {item.ToString()}");
                }
            }

            public void Remove(object item)
            {
                if (item is Item)
                {
                    if (items.Contains(item))
                    {
                        items.Remove((item as Item));
                        money += (item as Item).itemPrice;
                        Console.WriteLine($"<Package.Remove>: {(item as Item).itemName} 删除成功");
                        Console.WriteLine($"当前余额为：{money}");
                    }
                    else
                    {
                        Console.WriteLine($"<Package.Remove>: 背包中没有{item}");
                    }
                }
                else
                {
                    Console.WriteLine("<Package.Remove>: 删除物品失败");
                }
            }

            public void Remove(string itemName)
            {
                Item item = null;
                foreach (var i in this.items)
                {
                    if ((i as Item).itemName == itemName)
                    {
                        item = i as Item;
                        break;
                    }
                }
                if (item == null)
                {
                    Console.WriteLine($"<Package.Remove>: 背包中没有物品: {itemName}");
                }
                else
                {
                    Remove(item);
                }
            }

        }
        #endregion

        #region Stack练习题
        static void CalcBin(int numDec)
        {
            Stack numBin = new Stack();
            bool isNegative = false;
            if (numDec < 0)
            {
                numDec = -numDec;
                isNegative = true;
            }
            while (numDec > 0)
            {
                numBin.Push(numDec % 2);
                numDec /= 2;

            }
            if (isNegative)
            {
                Console.Write("-");
            }
            while (numBin.Count > 0)
            {
                Console.Write(numBin.Pop());
            }
            Console.WriteLine();
        }
        #endregion

        #region Hashtable练习题
        class MonsterManager
        {
            private Hashtable _monsters;
            public Hashtable monsters
            {
                get { return _monsters; }
            }
            public MonsterManager()
            {
                _monsters = new Hashtable();
            }
            public void AddMonsterWithKey(int key, Monster monster)
            {
                if (_monsters.ContainsKey(key))
                {
                    Console.Write($"<MonsterManager.AddMonsterWithKey>: 要添加的键 {key} 已经存在，自动分配为：");
                    while (_monsters.ContainsKey(++key)) ;
                    Console.Write($"{key}\n");
                }
                if (monster is Monster)
                {
                    _monsters.Add(key, monster as Monster);
                    Console.WriteLine($"<MonsterManager.AddMonsterWithKey>: {key} : {monster}");
                }
                else
                {
                    Console.WriteLine("<MonsterManager.AddMonsterWithKey>: 要添加的不是怪物类，添加失败");
                }
            }

            public void RemoveMonsterByKey(int key)
            {
                if (_monsters.ContainsKey(key))
                {
                    Console.WriteLine($"<MonsterManager.RemoveMonsterByKey>: 已删除 {key} : {_monsters[key]}");
                    _monsters.Remove(key);
                }
                else
                {
                    Console.WriteLine($"<MonsterManager.RemoveMonsterByKey>: {key} 不存在，删除失败");
                }
            }
            public void RemoveMonsterByName(string monsterName)
            {
                bool isHave = false;
                foreach (int key in _monsters.Keys)
                {
                    if ((_monsters[key] as Monster).name == monsterName)
                    {
                        RemoveMonsterByKey(key);
                        isHave = true;
                        break;
                    }
                }
                if (!isHave)
                {
                    Console.WriteLine($"<MonsterManager.RemoveMonsterByName>: {monsterName} 不存在，删除失败");
                }
            }
        }
        #endregion

        #region List练习题
        class MonsterManager<T> where T : Monster
        {
            private List<T> _monsters;
            public List<T> monsters
            {
                get
                {
                    return _monsters;
                }
            }
            public MonsterManager()
            {
                _monsters = new List<T>();
            }
            public void AddOneMonster(T monster)
            {
                _monsters.Add(monster);
            }
            public void AddSomeMonsters(IEnumerable<T> monsters)
            {
                _monsters.AddRange(monsters);
            }
            public void AttackAll()
            {
                foreach (var monster in _monsters)
                {
                    if (monster is Boss)
                    {
                        (monster as Boss).BigSkill();
                    }
                    else if (monster is NPC)
                    {
                        (monster as NPC).Talk();
                    }
                }
            }
        }
        #endregion

        #region 字典练习题
        sealed class NumManager
        {
            private Dictionary<int, string> _table;
            private static NumManager _instance = new NumManager();
            public Dictionary<int, string> table
            {
                get
                {
                    return _table;
                }
            }
            public static NumManager Instance
            {
                get
                {
                    return _instance;
                }
            }
            private NumManager()
            {
                _table = new Dictionary<int, string>()
                {
                    { 0,"零" },{ 1,"壹" },{ 2,"贰" },{ 3,"叁" },{ 4,"肆" },{ 5," 伍" },{ 6,"陆" },{ 7,"柒" },{8,"捌"},{ 9,"玖" }
                };
            }
            public string ArabToChinese(int num)
            {
                string res = null;
                bool isNegative = false;
                if (num == 0) return _table[0];
                if (num < 0)
                {
                    isNegative = true;
                    num = -num;
                }
                while (num > 0)
                {
                    res = _table[num % 10] + res;
                    num /= 10;
                }
                return isNegative ? ("负" + res) : res;
            }
        }
        #endregion

        #region 顺序存储和链式存储练习题
        sealed class Node<T>
        {
            private T _value;
            public Node<T> next;
            public T value
            {
                get { return value; }
            }
            public Node()
            {
                _value = default(T);
                next = null;
            }
            public Node(T value)
            {
                _value = value;
                next = null;
            }
            public Node<T> AddNode(Node<T> root, T value)
            {
                Node<T> temp = root;
                while (temp.next != null) temp = temp.next;
                temp.next = new Node<T>(value);
                return root;
            }
            public void Foreach(Node<T> root)
            {
                Node<T> current = root;
                while (current != null)
                {
                    Console.Write($"{current._value} -> ");
                    current = current.next;
                }
                Console.WriteLine();
            }
        }
        #endregion

        public delegate void MyFunVoidVoid();
        public delegate int MyFunIntVoid();

        static void Main()
        {
            MyFunVoidVoid f = new MyFunVoidVoid(() => Console.WriteLine("委托函数"));
        }
    }

    #region 拓展方法练习题
    public static class Extention
    {
        public static void Suicide(this Program.Player player)
        {
            Console.WriteLine($"{player.name} 自杀了。");
        }
    }
    #endregion
}