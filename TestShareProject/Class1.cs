namespace Test_share_project
{
    public class Class1
    {
        [CommandMethod(nameof(HelloWorld))]
        public void HelloWorld()
        {
            "Hello World".Print();
        }

        [CommandMethod(nameof(HelloWorld05))]
        public void HelloWorld05()
        {
            using DBTrans tr = new();
            tr.CurrentSpace.AddEntity(new Line(new Point3d(0, 0, 0), new Point3d(100, 100, 0)));
            Env.Editor.WriteMessage("Hello World 05");
        }
    }
}
