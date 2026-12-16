static int Total(int quantity,int unitPrice)=>checked(quantity*unitPrice);
if(args is ["test",var expected])
{
    if(Total(2,7)!=int.Parse(expected))return 42;
    Console.WriteLine("PASS artifact self-test");
    return 0;
}
Console.WriteLine(Total(2,7));
return 0;
