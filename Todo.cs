using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
public class Entry { public string Title{get;set;} public bool Done{get;set;} public bool Star{get;set;} }
public class Board { public string Name{get;set;} public List<Entry> Items=new List<Entry>(); public override string ToString(){return Name+"    "+Items.Count(x=>!x.Done);} }
class Todo {
const string ui=@"<Window xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' Title='拾记  ·  Todo' Width='850' Height='600' MinWidth='670' MinHeight='460' WindowStartupLocation='CenterScreen' FontFamily='Microsoft YaHei UI' FontSize='14' Background='#F7F8FC' Foreground='#222941'>
<Window.Resources>
<Style TargetType='Button'><Setter Property='Background' Value='#E8EBF6'/><Setter Property='Foreground' Value='#455177'/><Setter Property='Cursor' Value='Hand'/><Setter Property='Padding' Value='12,7'/><Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'><Border x:Name='box' CornerRadius='8' Background='{TemplateBinding Background}' Padding='{TemplateBinding Padding}'><ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/></Border><ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='box' Property='Opacity' Value='0.72'/></Trigger></ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter></Style>
<Style TargetType='TextBox'><Setter Property='BorderThickness' Value='0'/><Setter Property='Padding' Value='8,7'/><Setter Property='VerticalContentAlignment' Value='Center'/></Style>
<Style TargetType='ListBox'><Setter Property='BorderThickness' Value='0'/><Setter Property='Background' Value='Transparent'/><Setter Property='HorizontalContentAlignment' Value='Stretch'/><Setter Property='ScrollViewer.HorizontalScrollBarVisibility' Value='Disabled'/><Setter Property='VirtualizingPanel.VirtualizationMode' Value='Recycling'/></Style>
</Window.Resources>
<Grid><Grid.ColumnDefinitions><ColumnDefinition Width='195'/><ColumnDefinition/></Grid.ColumnDefinitions>
<Border Background='#202942' Padding='16,24'><DockPanel>
<TextBlock DockPanel.Dock='Top' Foreground='White' FontSize='23' FontWeight='Bold' Margin='6,0,0,28'>拾记  <Run FontSize='11' Foreground='#AEBBF6'>TODO</Run></TextBlock>
<TextBlock DockPanel.Dock='Top' Foreground='#B1BDDA' Margin='6,0,0,10'>我的清单</TextBlock>
<Button DockPanel.Dock='Bottom' Name='desktop' Margin='0,8,0,0'>显示桌面便签</Button><Button DockPanel.Dock='Bottom' Name='create' Background='#354263' Foreground='White'>＋ 新建清单</Button>
<ListBox Name='boards' Margin='0,0,0,12'><ListBox.ItemContainerStyle><Style TargetType='ListBoxItem'><Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ListBoxItem'><Border Name='b' Padding='10,10' Margin='0,2' CornerRadius='8' Background='Transparent'><TextBlock Foreground='White' Text='{Binding}' TextTrimming='CharacterEllipsis'/></Border><ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='b' Property='Background' Value='#344264'/></Trigger><Trigger Property='IsSelected' Value='True'><Setter TargetName='b' Property='Background' Value='#5667DB'/></Trigger></ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter></Style></ListBox.ItemContainerStyle></ListBox>
</DockPanel></Border>
<DockPanel Grid.Column='1' Margin='26,24'>
<DockPanel DockPanel.Dock='Top'><StackPanel DockPanel.Dock='Right' Orientation='Horizontal'><Button Name='rename'>改名</Button><Button Name='remove' Margin='6,0,0,0'>删除清单</Button></StackPanel><TextBlock Name='heading' TextTrimming='CharacterEllipsis' FontSize='24' FontWeight='Bold'/></DockPanel>
<TextBlock Name='stats' DockPanel.Dock='Top' Foreground='#697490' Margin='0,8'/>
<ProgressBar Name='bar' DockPanel.Dock='Top' Height='4' BorderThickness='0' Background='#DFE4F3' Foreground='#28B393'/>
<Border DockPanel.Dock='Top' Background='White' CornerRadius='10' Padding='6' Margin='0,20,0,14'><DockPanel><Button Name='add' DockPanel.Dock='Right' Background='#5364DB' Foreground='White'>＋ 添加</Button><Grid><TextBox Name='input'/><TextBlock Name='hint' IsHitTestVisible='False' Margin='10,0' VerticalAlignment='Center' Foreground='#8991AA'>记一件事，回车添加</TextBlock></Grid></DockPanel></Border>
<DockPanel DockPanel.Dock='Top' Margin='0,0,0,12'><CheckBox Name='hide' DockPanel.Dock='Right' VerticalAlignment='Center' Margin='10,0'>隐藏已完成</CheckBox><TextBlock VerticalAlignment='Center' Foreground='#697490'>搜索  </TextBlock><TextBox Name='search' ToolTip='搜索当前清单 Ctrl+F'/></DockPanel>
<DockPanel DockPanel.Dock='Bottom' Margin='0,12,0,0'><Button Name='undo' DockPanel.Dock='Right'>撤销删除</Button><TextBlock Name='status' VerticalAlignment='Center' Foreground='#697490' FontSize='12'/></DockPanel>
<Grid><TextBlock Name='empty' VerticalAlignment='Center' HorizontalAlignment='Center' Foreground='#697490'/>
<ListBox Name='tasks'><ListBox.ItemTemplate><DataTemplate>
<Border Background='White' CornerRadius='8' Margin='0,2' Padding='10,8'><DockPanel>
<CheckBox Name='done' VerticalAlignment='Center' IsChecked='{Binding Done,Mode=OneWay}' ToolTip='完成或恢复'/>
<Button Name='del' DockPanel.Dock='Right' Background='Transparent' Foreground='#B45767' ToolTip='删除' FontSize='18' Padding='9,2'>×</Button>
<Button Name='pin' DockPanel.Dock='Right' Background='Transparent' Foreground='#CB881F' ToolTip='置顶或取消置顶' FontSize='19' Padding='9,2'>☆</Button>
<TextBlock Name='label' Margin='12,0' Text='{Binding Title}' TextWrapping='Wrap' VerticalAlignment='Center'/>
</DockPanel></Border><DataTemplate.Triggers>
<DataTrigger Binding='{Binding Done}' Value='True'><Setter TargetName='label' Property='TextDecorations' Value='Strikethrough'/><Setter TargetName='label' Property='Foreground' Value='#8791A5'/></DataTrigger>
<DataTrigger Binding='{Binding Star}' Value='True'><Setter TargetName='pin' Property='Content' Value='★'/></DataTrigger>
</DataTemplate.Triggers></DataTemplate></ListBox.ItemTemplate></ListBox></Grid>
</DockPanel></Grid></Window>";
Window w; ListBox boards,tasks; TextBox input,search; List<Board> data=new List<Board>(); Board current; Stack<Action> history=new Stack<Action>();
string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ShijiTodo","lists.xml");
XmlSerializer xml=new XmlSerializer(typeof(List<Board>));
T Get<T>(string id){return (T)w.FindName(id);}
void Click(string id,Action a){Get<Button>(id).Click+=delegate{a();};}
void Save(){
Directory.CreateDirectory(Path.GetDirectoryName(path));
using(var f=File.Create(path+".tmp"))xml.Serialize(f,data);
if(File.Exists(path))File.Replace(path+".tmp",path,path+".bak");else File.Move(path+".tmp",path);
}
void Refresh(){
boards.Items.Refresh();
Get<TextBlock>("heading").Text=current.Name;
int n=current.Items.Count,k=current.Items.Count(x=>x.Done);
Get<TextBlock>("stats").Text=String.Format("{0} 件待办    ·    已完成 {1} / {2}",n-k,k,n);
Get<ProgressBar>("bar").Value=n==0?0:100.0*k/n;
var rows=current.Items.Where(x=>(!x.Done||Get<CheckBox>("hide").IsChecked!=true)&&x.Title.IndexOf(search.Text.Trim(),StringComparison.OrdinalIgnoreCase)>=0).OrderBy(x=>x.Done).ThenByDescending(x=>x.Star).ToList();
tasks.ItemsSource=rows;SyncNote();
Get<TextBlock>("empty").Text=rows.Count>0?"":n==0?"把第一件想记住的事写在上方。":search.Text.Trim().Length>0?"没有找到匹配的事项":"全部完成，休息一下吧！";
Get<Button>("undo").Visibility=history.Count>0?Visibility.Visible:Visibility.Collapsed;
Get<Button>("remove").IsEnabled=data.Count>1;
}
void Changed(){
Refresh();
try{Save();Get<TextBlock>("status").Text="已保存到本机";}catch(Exception e){MessageBox.Show("保存失败，请检查磁盘权限。\n"+e.Message);}
}
void Select(Board b){current=b;boards.Items.Refresh();boards.SelectedItem=b;search.Clear();Refresh();}
void Add(){
string s=input.Text.Trim();if(s=="")return;
var item=new Entry{Title=s};current.Items.Insert(0,item);input.Clear();search.Clear();Changed();tasks.ScrollIntoView(item);input.Focus();
}
void Edit(bool create){
var d=new Window{Owner=w,Title=create?"新建清单":"清单改名",Width=340,Height=155,ResizeMode=ResizeMode.NoResize,WindowStartupLocation=WindowStartupLocation.CenterOwner};
var p=new StackPanel{Margin=new Thickness(16)};var t=new TextBox{Text=create?"":current.Name,FontSize=16,Padding=new Thickness(4)};
var ok=new Button{Content="确定",IsDefault=true,Margin=new Thickness(0,10,0,0),Height=30};
p.Children.Add(t);p.Children.Add(ok);d.Content=p;
ok.Click+=delegate{if(t.Text.Trim().Length>0)d.DialogResult=true;};t.SelectAll();t.Focus();
if(d.ShowDialog()!=true)return;
if(create){var b=new Board{Name=t.Text.Trim()};data.Add(b);Select(b);}else current.Name=t.Text.Trim();
Changed();
}
void Remove(){
if(data.Count<2)return;var b=current;int i=data.IndexOf(b);
if(MessageBox.Show(w,"删除「"+b.Name+"」和其中的 "+b.Items.Count+" 件事项？","删除清单",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
data.Remove(b);history.Push(delegate{data.Insert(i,b);Select(b);});Select(data[0]);Changed();
}
void Row(object sender,RoutedEventArgs e){
var c=e.OriginalSource as FrameworkElement;if(c==null)return;var x=c.DataContext as Entry;if(x==null)return;
if(c.Name=="done")x.Done=!x.Done;
else if(c.Name=="pin")x.Star=!x.Star;
else if(c.Name=="del"){var b=current;int i=b.Items.IndexOf(x);b.Items.Remove(x);history.Push(delegate{b.Items.Insert(i,x);Select(b);});}
else return;Changed();
}
void Undo(){if(history.Count>0){history.Pop()();Changed();}}
Window note;
ListBox mini;
TextBox quick;
bool quitting;
string prefs {get{return path+".desktop";}}
void SyncNote(){
if(note==null)return;
var rows=current.Items.Where(x=>!x.Done).OrderByDescending(x=>x.Star).ToList();
mini.ItemsSource=rows;
((TextBlock)note.FindName("title")).Text=current.Name+"  ·  "+rows.Count;
((TextBlock)note.FindName("clear")).Visibility=rows.Count==0?Visibility.Visible:Visibility.Collapsed;
}
void Remember(){
try{Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllLines(prefs,new[]{note.IsVisible.ToString(),note.Topmost.ToString(),note.Left.ToString("R",System.Globalization.CultureInfo.InvariantCulture),note.Top.ToString("R",System.Globalization.CultureInfo.InvariantCulture),data.IndexOf(current).ToString()});}
catch(IOException){}catch(UnauthorizedAccessException){}
}
void RestoreMain(){
w.Show();if(w.WindowState==WindowState.Minimized)w.WindowState=WindowState.Normal;w.Activate();
}
void ToggleNote(){
if(note.IsVisible){RestoreMain();note.Hide();}
else{SyncNote();note.Show();note.Activate();}
Get<Button>("desktop").Content=note.IsVisible?"隐藏桌面便签":"显示桌面便签";
Remember();
}
void SetupNote(bool test){
note=(Window)XamlReader.Parse(@"<Window xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' Title='拾记 · 桌面便签' Width='320' Height='390' WindowStyle='None' ResizeMode='NoResize' ShowInTaskbar='False' FontFamily='Microsoft YaHei UI' FontSize='13' Background='#F4F6FE'>
<Border BorderBrush='#BAC4E8' BorderThickness='1'><DockPanel>
<Border Name='handle' DockPanel.Dock='Top' Background='#293658' Padding='12,10' Cursor='SizeAll'><DockPanel>
<Button DockPanel.Dock='Right' Name='dismiss' Padding='7,2' Background='Transparent' Foreground='White' ToolTip='关闭便签，返回主窗口'>×</Button>
<Button DockPanel.Dock='Right' Name='open' Padding='7,2' Background='#465583' Foreground='White'>主窗口</Button>
<TextBlock Name='title' Foreground='White' FontWeight='Bold' VerticalAlignment='Center' TextTrimming='CharacterEllipsis'/></DockPanel></Border>
<DockPanel DockPanel.Dock='Bottom' Margin='12,5,12,10'><CheckBox Name='above' DockPanel.Dock='Right'>始终置顶</CheckBox><TextBlock Foreground='#657294'>仅显示未完成事项</TextBlock></DockPanel>
<DockPanel DockPanel.Dock='Top' Margin='10'><Button Name='plus' DockPanel.Dock='Right' Background='#5364DB' Foreground='White'>＋</Button><Grid><TextBox Name='quick'/><TextBlock Name='placeholder' VerticalAlignment='Center' Margin='10,0' Foreground='#8691AC' IsHitTestVisible='False'>添加待办</TextBlock></Grid></DockPanel>
<Grid Margin='6,0'><TextBlock Name='clear' VerticalAlignment='Center' HorizontalAlignment='Center' Foreground='#657294'>暂无待办</TextBlock><ListBox Name='mini'/></Grid>
</DockPanel></Border></Window>");
note.Resources=w.Resources;
mini=(ListBox)note.FindName("mini");mini.ItemTemplate=tasks.ItemTemplate;
mini.AddHandler(Button.ClickEvent,new RoutedEventHandler(Row));
quick=(TextBox)note.FindName("quick");
quick.TextChanged+=delegate{((TextBlock)note.FindName("placeholder")).Visibility=quick.Text.Length==0?Visibility.Visible:Visibility.Hidden;};
Action append=delegate{string s=quick.Text.Trim();if(s=="")return;var x=new Entry{Title=s};current.Items.Insert(0,x);quick.Clear();Changed();mini.ScrollIntoView(x);quick.Focus();};
quick.KeyDown+=(s,e)=>{if(e.Key==Key.Enter)append();};
((Button)note.FindName("plus")).Click+=delegate{append();};
((Button)note.FindName("open")).Click+=delegate{RestoreMain();};
((Button)note.FindName("dismiss")).Click+=delegate{ToggleNote();};
((Border)note.FindName("handle")).MouseLeftButtonDown+=(s,e)=>{if(e.LeftButton==MouseButtonState.Pressed){note.DragMove();Remember();}};
var a=SystemParameters.WorkArea;note.Left=a.Right-note.Width-24;note.Top=a.Top+40;
var above=(CheckBox)note.FindName("above");
above.Click+=delegate{note.Topmost=above.IsChecked==true;Remember();};
Click("desktop",ToggleNote);
note.Closing+=(s,e)=>{if(!quitting){e.Cancel=true;ToggleNote();}};
w.Closing+=(s,e)=>{Remember();if(note.IsVisible){e.Cancel=true;w.Hide();}else{quitting=true;note.Close();}};
SyncNote();
if(test)return;
try{
if(File.Exists(prefs)){
var p=File.ReadAllLines(prefs);double left,top;int index;
if(p.Length<5)return;
above.IsChecked=note.Topmost=p[1]=="True";
if(double.TryParse(p[2],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out left)&&double.TryParse(p[3],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out top)&&left>=SystemParameters.VirtualScreenLeft&&left+note.Width<=SystemParameters.VirtualScreenLeft+SystemParameters.VirtualScreenWidth&&top>=SystemParameters.VirtualScreenTop&&top+note.Height<=SystemParameters.VirtualScreenTop+SystemParameters.VirtualScreenHeight){note.Left=left;note.Top=top;}
if(p[0]=="True"){if(int.TryParse(p[4],out index)&&index>=0&&index<data.Count)Select(data[index]);w.ContentRendered+=delegate{if(!note.IsVisible)ToggleNote();};}
}
}catch(IOException){}catch(UnauthorizedAccessException){}
}

void Run(bool test){
if(test)path=Path.Combine(Environment.CurrentDirectory,"work","test.xml");
if(File.Exists(path))using(var f=File.OpenRead(path))data=(List<Board>)xml.Deserialize(f);
if(data.Count==0)data.Add(new Board{Name="收件箱"});
w=(Window)XamlReader.Parse(ui);boards=Get<ListBox>("boards");tasks=Get<ListBox>("tasks");input=Get<TextBox>("input");search=Get<TextBox>("search");
boards.ItemsSource=data;
boards.SelectionChanged+=delegate{var b=boards.SelectedItem as Board;if(b!=null&&current!=b){current=b;search.Clear();Refresh();}};
Select(data[0]);Get<TextBlock>("status").Text="本机自动保存   ·   Ctrl+N 新建清单";
Click("create",()=>Edit(true));Click("rename",()=>Edit(false));Click("remove",Remove);Click("add",Add);Click("undo",Undo);
Get<CheckBox>("hide").Click+=delegate{Refresh();};search.TextChanged+=delegate{Refresh();};
input.TextChanged+=delegate{Get<TextBlock>("hint").Visibility=input.Text.Length==0?Visibility.Visible:Visibility.Hidden;};
input.KeyDown+=(s,e)=>{if(e.Key==Key.Enter)Add();};
tasks.AddHandler(Button.ClickEvent,new RoutedEventHandler(Row));
w.PreviewKeyDown+=(s,e)=>{if(Keyboard.Modifiers==ModifierKeys.Control){if(e.Key==Key.N)Edit(true);if(e.Key==Key.F){search.Focus();search.SelectAll();}}if(e.Key==Key.Escape){search.Clear();input.Focus();}};
SetupNote(test);if(test){var second=new Board{Name="学习"};data.Add(second);Select(second);quick.Text="测试";((Button)note.FindName("plus")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));note.Measure(new Size(320,390));note.Arrange(new Rect(0,0,320,390));note.UpdateLayout();if(mini.Items.Count!=1)throw new Exception("widget");w.Measure(new Size(850,600));w.Arrange(new Rect(0,0,850,600));w.UpdateLayout();if(tasks.Items.Count==0||!File.Exists(path))throw new Exception("test");var item=current.Items[0];foreach(string id in new[]{"pin","done","del"}){var btn=new Button{Name=id,DataContext=item};Row(btn,new RoutedEventArgs(Button.ClickEvent,btn));}if(!item.Done||!item.Star||tasks.Items.Count!=0)throw new Exception("actions");Undo();if(mini.Items.Count!=0||tasks.Items.Count!=1||current!=second)throw new Exception("undo");search.Text="abc";if(tasks.Items.Count!=0)throw new Exception("search");Select(data[0]);if(current==second)throw new Exception("switch");using(var f=File.OpenRead(path))if(((List<Board>)xml.Deserialize(f)).Last().Items.Count!=1)throw new Exception("save");w.Opacity=note.Opacity=0;w.ShowInTaskbar=false;w.Show();ToggleNote();w.Close();if(w.IsVisible||!note.IsVisible)throw new Exception("hide main");ToggleNote();if(!w.IsVisible||note.IsVisible)throw new Exception("restore");w.Close();return;}
w.ContentRendered+=delegate{input.Focus();};new Application().Run(w);
}
[STAThread] static void Main(string[] args){
bool test=args.Contains("--test");bool first;
using(var mutex=new System.Threading.Mutex(true,test?"ShijiTodoTest":"ShijiTodoLocalV1",out first)){
if(!first){MessageBox.Show("拾记已在运行，请从任务栏打开。");return;}
try{new Todo().Run(test);}catch(Exception e){if(test){File.WriteAllText("work/error.txt",e.ToString());Environment.ExitCode=1;}else MessageBox.Show(e.Message,"拾记");}
}}
}



