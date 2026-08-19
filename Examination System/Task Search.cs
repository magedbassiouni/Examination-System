////1.Protected Internal

////protected internal معناها أن العضو يمكن الوصول إليه إذا تحقق أي شرط من الشرطين:

////الوصول من داخل نفس الـ Assembly بسبب internal.
////أو الوصول من Class مشتقة Derived Class بسبب protected.
////Syntax
////class Parent
////{
////    protected internal int x = 10;
////}
////Example
////class Parent
////{
////    protected internal int x = 10;
////}

////class Child : Parent
////{
////    public void Show()
////    {
////        Console.WriteLine(x);
////    }
////}

////هنا Child تستطيع الوصول إلى x لأنها وارثة من Parent.

////كما يمكن الوصول إليه من Class أخرى داخل نفس الـ Assembly حتى لو لم تكن وارثة

//========================================================================================================
//2. Private Protected

//private protected معناها أن العضو يمكن الوصول إليه فقط إذا تحقق الشرطان معًا:

//الـ Class تكون Derived Class.
//وتكون داخل نفس الـ Assembly.
//Syntax
//class Parent
//{
//    private protected int y = 20;
//}
//Example
//class Parent
//{
//    private protected int y = 20;
//}

//class Child : Parent
//{
//    public void Show()
//    {
//        Console.WriteLine(y);
//    }
//}

//هنا الوصول مسموح لأن Child:

//وارثة من Parent.
//موجودة في نفس الـ Assembly.


////لكن إذا كانت Child في Assembly مختلف، فلن تستطيع الوصول إلى y.