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
[assembly:System.Reflection.AssemblyProduct("Pinbit")][assembly:System.Reflection.AssemblyTitle("Pinbit")][assembly:System.Reflection.AssemblyVersion("1.2.0.0")]public class Entry { public string Id=Guid.NewGuid().ToString(); public bool Active{get;set;} public string Title{get;set;} public bool Done{get;set;} public bool Star{get;set;} }
public class Board { public string Id=Guid.NewGuid().ToString(); public int CountOpen {get{return Items.Count(x=>!x.Done);}} public string Name{get;set;} public List<Entry> Items=new List<Entry>(); public override string ToString(){return Name+"    "+Items.Count(x=>!x.Done);} }
class Todo {
const string ui=@"<Window xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' Title='Pinbit' Width='1130' Height='720' MinWidth='890' MinHeight='460' WindowStartupLocation='CenterScreen' FontFamily='Microsoft YaHei UI' FontSize='14' Background='White' Foreground='#222941'>
<Window.Resources>
<Style TargetType='Button'><Setter Property='Background' Value='#E8EBF6'/><Setter Property='Foreground' Value='#455177'/><Setter Property='Cursor' Value='Hand'/><Setter Property='Padding' Value='12,7'/><Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'><Border x:Name='box' CornerRadius='8' Background='{TemplateBinding Background}' Padding='{TemplateBinding Padding}'><ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/></Border><ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='box' Property='Opacity' Value='0.72'/></Trigger></ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter></Style>
<Style TargetType='TextBox'><Setter Property='BorderThickness' Value='0'/><Setter Property='Padding' Value='8,7'/><Setter Property='VerticalContentAlignment' Value='Center'/></Style>
<Style TargetType='ListBox'><Setter Property='BorderThickness' Value='0'/><Setter Property='Background' Value='Transparent'/><Setter Property='HorizontalContentAlignment' Value='Stretch'/><Setter Property='ScrollViewer.HorizontalScrollBarVisibility' Value='Disabled'/><Setter Property='VirtualizingPanel.VirtualizationMode' Value='Recycling'/></Style>
<DataTemplate x:Key='card'><Border Background='White' BorderBrush='#E2E5EE' BorderThickness='1' CornerRadius='9' Margin='1,1,1,7' Padding='11,12,9,7'><StackPanel>
<DockPanel><CheckBox Name='done' Margin='0,3,9,0' VerticalAlignment='Top' IsChecked='{Binding Done,Mode=OneWay}' ToolTip='完成或恢复'/><TextBlock Name='label' Text='{Binding Title}' TextWrapping='Wrap' LineHeight='21'/></DockPanel>
<DockPanel Margin='0,10,0,0'><Button Name='del' DockPanel.Dock='Right' Background='Transparent' Foreground='#8A92A6' ToolTip='删除' FontSize='17' Padding='6,1'>×</Button>
<Button Name='pin' DockPanel.Dock='Right' Background='Transparent' Foreground='#8791A5' ToolTip='置顶或取消置顶' FontSize='17' Padding='6,1'>☆</Button>
<Button Name='move' HorizontalAlignment='Left' FontSize='12' Padding='9,4' Background='#F0ECFF' Foreground='#563DC1'>开始 →</Button></DockPanel>
</StackPanel></Border><DataTemplate.Triggers>
<DataTrigger Binding='{Binding Active}' Value='True'><Setter TargetName='move' Property='Content' Value='进行中 · 暂停'/><Setter TargetName='move' Property='Background' Value='#FFF2D8'/><Setter TargetName='move' Property='Foreground' Value='#955509'/></DataTrigger>
<DataTrigger Binding='{Binding Done}' Value='True'><Setter TargetName='label' Property='TextDecorations' Value='Strikethrough'/><Setter TargetName='label' Property='Foreground' Value='#798297'/><Setter TargetName='move' Property='Content' Value='重新开始'/></DataTrigger>
<DataTrigger Binding='{Binding Star}' Value='True'><Setter TargetName='pin' Property='Content' Value='★'/><Setter TargetName='pin' Property='Foreground' Value='#DA8D12'/></DataTrigger>
</DataTemplate.Triggers></DataTemplate>
<Style TargetType='ListBoxItem'><Setter Property='HorizontalContentAlignment' Value='Stretch'/><Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ListBoxItem'><ContentPresenter/></ControlTemplate></Setter.Value></Setter></Style>
</Window.Resources><Grid><Grid.ColumnDefinitions><ColumnDefinition Width='202'/><ColumnDefinition/></Grid.ColumnDefinitions>
<Border Background='#F6F5FA' BorderBrush='#E2E5ED' BorderThickness='0,0,1,0' Padding='15,24'><DockPanel>
<StackPanel DockPanel.Dock='Top' Orientation='Horizontal' Margin='5,0,0,32'><Image Name='brand' Width='36' Height='36'/><TextBlock FontFamily='Segoe UI' FontSize='24' FontWeight='Bold' Margin='10,0' Foreground='#26203E'>Pinbit</TextBlock></StackPanel>
<TextBlock DockPanel.Dock='Top' Foreground='#727B90' FontSize='12' Margin='8,0,0,10'>我的清单</TextBlock>
<Button DockPanel.Dock='Bottom' Name='desktop' Background='#EDE9FC' Margin='0,12,0,0'>显示桌面便签</Button>
<Button DockPanel.Dock='Bottom' Name='create' Background='White'>＋ 新建清单</Button>
<ListBox Name='boards'><ListBox.ItemContainerStyle><Style TargetType='ListBoxItem'><Setter Property='Cursor' Value='Hand'/><Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ListBoxItem'><Border Name='b' Padding='10,11' Margin='0,2' CornerRadius='8' Background='Transparent'><DockPanel><TextBlock Text='{Binding CountOpen}' DockPanel.Dock='Right' FontSize='12' Margin='6,1,0,0' Foreground='#626C88'/><TextBlock FontFamily='Segoe MDL2 Assets' Margin='0,3,9,0' Text='&#xE8FD;'/><TextBlock Text='{Binding Name}' TextTrimming='CharacterEllipsis'/></DockPanel></Border><ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='b' Property='Background' Value='#EAECF2'/></Trigger><Trigger Property='IsSelected' Value='True'><Setter TargetName='b' Property='Background' Value='#E8E3FF'/><Setter Property='Foreground' Value='#5435C1'/><Setter Property='FontWeight' Value='SemiBold'/></Trigger></ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter></Style></ListBox.ItemContainerStyle></ListBox>
</DockPanel></Border>
<DockPanel Grid.Column='1' Margin='25,24'>
<DockPanel DockPanel.Dock='Top'><StackPanel DockPanel.Dock='Right' Orientation='Horizontal'><Button Name='rename' Background='#F4F5F9'>改名</Button><Button Name='remove' Margin='6,0,0,0' Background='#F4F5F9'>删除清单</Button></StackPanel><TextBlock Name='heading' TextTrimming='CharacterEllipsis' FontSize='25' FontWeight='Bold'/></DockPanel>
<DockPanel DockPanel.Dock='Top' Margin='0,10,0,20'><TextBlock Name='stats' Foreground='#697490' FontSize='13'/><ProgressBar Name='bar' Margin='18,0,0,0' Height='5' BorderThickness='0' Background='#ECEEF5' Foreground='#705CF6'/></DockPanel>
<DockPanel DockPanel.Dock='Top' Margin='0,0,0,18'><CheckBox Name='hide' DockPanel.Dock='Right' VerticalAlignment='Center' Margin='14,0'>隐藏已完成</CheckBox><Border BorderBrush='#DEE2EA' BorderThickness='1' CornerRadius='8'><DockPanel><TextBlock Margin='12,0,0,0' VerticalAlignment='Center' FontFamily='Segoe MDL2 Assets' Text='&#xE721;'/><Grid><TextBox Name='search' Margin='2'/><TextBlock IsHitTestVisible='False' Margin='12,0' VerticalAlignment='Center' Foreground='#848CA1' Text='搜索当前清单    Ctrl + F'><TextBlock.Style><Style TargetType='TextBlock'><Setter Property='Visibility' Value='Collapsed'/><Style.Triggers><DataTrigger Binding='{Binding Text,ElementName=search}' Value=''><Setter Property='Visibility' Value='Visible'/></DataTrigger></Style.Triggers></Style></TextBlock.Style></TextBlock></Grid></DockPanel></Border></DockPanel>
<DockPanel DockPanel.Dock='Bottom' Margin='0,10,0,0'><Button Name='undo' DockPanel.Dock='Right'>撤销删除</Button><TextBlock Name='status' VerticalAlignment='Center' Foreground='#697490' FontSize='12'/></DockPanel>
<Border DockPanel.Dock='Bottom' Background='White' BorderBrush='#D6DAEA' BorderThickness='1' CornerRadius='10' Padding='6' Margin='0,16,0,0'><DockPanel><Button Name='add' DockPanel.Dock='Right' Background='#6544DE' Foreground='White'>＋ 添加任务</Button><Grid><TextBox Name='input'/><TextBlock Name='hint' IsHitTestVisible='False' Margin='10,0' VerticalAlignment='Center' Foreground='#79829A'>记一件事，回车添加</TextBlock></Grid></DockPanel></Border>
<Grid><Grid.ColumnDefinitions><ColumnDefinition/><ColumnDefinition/><ColumnDefinition Name='last'/></Grid.ColumnDefinitions>
<Border Grid.Column='0' Background='#F6F5FA' CornerRadius='12' Padding='7,13,7,7' Margin='0,0,6,0'><DockPanel>
<StackPanel DockPanel.Dock='Top' Orientation='Horizontal' Margin='7,0,0,12'><Ellipse Width='9' Height='9' Fill='#8796AE'/><TextBlock FontWeight='SemiBold' Margin='8,0'>待办</TextBlock><Border Background='#E6E9F0' CornerRadius='8' Padding='7,1'><TextBlock Name='count0' FontSize='12' Foreground='#515C73'/></Border></StackPanel>
<Grid><TextBlock Name='empty0' Margin='0,35' HorizontalAlignment='Center' Foreground='#8791A5' FontSize='12'/><ListBox Name='tasks'/></Grid>
</DockPanel></Border>

<Border Grid.Column='1' Background='#F6F5FA' CornerRadius='12' Padding='7,13,7,7' Margin='6,0,6,0'><DockPanel>
<StackPanel DockPanel.Dock='Top' Orientation='Horizontal' Margin='7,0,0,12'><Ellipse Width='9' Height='9' Fill='#E79A29'/><TextBlock FontWeight='SemiBold' Margin='8,0'>进行中</TextBlock><Border Background='#E6E9F0' CornerRadius='8' Padding='7,1'><TextBlock Name='count1' FontSize='12' Foreground='#515C73'/></Border></StackPanel>
<Grid><TextBlock Name='empty1' Margin='0,35' HorizontalAlignment='Center' Foreground='#8791A5' FontSize='12'/><ListBox Name='active'/></Grid>
</DockPanel></Border>

<Border Grid.Column='2' Background='#F6F5FA' CornerRadius='12' Padding='7,13,7,7' Margin='6,0,0,0'><DockPanel>
<StackPanel DockPanel.Dock='Top' Orientation='Horizontal' Margin='7,0,0,12'><Ellipse Width='9' Height='9' Fill='#23A67E'/><TextBlock FontWeight='SemiBold' Margin='8,0'>已完成</TextBlock><Border Background='#E6E9F0' CornerRadius='8' Padding='7,1'><TextBlock Name='count2' FontSize='12' Foreground='#515C73'/></Border></StackPanel>
<Grid><TextBlock Name='empty2' Margin='0,35' HorizontalAlignment='Center' Foreground='#8791A5' FontSize='12'/><ListBox Name='finished'/></Grid>
</DockPanel></Border>

</Grid></DockPanel></Grid></Window>";
Window w; ListBox boards,tasks; TextBox input,search; List<Board> data=new List<Board>(); Board current; Stack<Action> history=new Stack<Action>();
string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ShijiTodo","lists.json");
XmlSerializer xml=new XmlSerializer(typeof(List<Board>));
T Get<T>(string id){return (T)w.FindName(id);}
void Click(string id,Action a){Get<Button>(id).Click+=delegate{a();};}
ListBox[] lanes;
string legacy {get{return Path.ChangeExtension(path,".xml");}}
string baseline;
System.Web.Script.Serialization.JavaScriptSerializer codec=new System.Web.Script.Serialization.JavaScriptSerializer{MaxJsonLength=Int32.MaxValue};
string Encode(List<Board> list){
return codec.Serialize(new {schemaVersion=1,lists=list.Select(b=>new {id=b.Id,name=b.Name,tasks=b.Items.Select(x=>new {id=x.Id,title=x.Title,status=x.Done?"done":x.Active?"in_progress":"todo",starred=x.Star}).ToArray()}).ToArray()});
}
Dictionary<string,object> Fields(object value,params string[] keys){
var d=value as Dictionary<string,object>;
if(d==null||d.Count!=keys.Length||!keys.All(k=>d.ContainsKey(k)&&d[k]!=null))throw new InvalidDataException("JSON 字段不符合格式");
return d;
}
List<Board> Decode(string json){
var root=Fields(codec.DeserializeObject(json),"schemaVersion","lists");
if(!object.Equals(root["schemaVersion"],1))throw new InvalidDataException("不支持的数据版本");
var result=new List<Board>();var ids=new HashSet<string>();
foreach(var obj in (object[])root["lists"]){
var b=Fields(obj,"id","name","tasks");
var board=new Board{Id=(string)b["id"],Name=(string)b["name"]};
if(string.IsNullOrWhiteSpace(board.Name)||string.IsNullOrWhiteSpace(board.Id)||!ids.Add(board.Id))throw new InvalidDataException("清单名称或 ID 无效");
foreach(var row in (object[])b["tasks"]){
var t=Fields(row,"id","title","status","starred");
string state=(string)t["status"];
var item=new Entry{Id=(string)t["id"],Title=(string)t["title"],Done=state=="done",Active=state=="in_progress",Star=(bool)t["starred"]};
if(string.IsNullOrWhiteSpace(item.Title)||string.IsNullOrWhiteSpace(item.Id)||!ids.Add(item.Id)||!new[]{"todo","done","in_progress"}.Contains(state))throw new InvalidDataException("任务字段或 ID 无效");
board.Items.Add(item);
}
result.Add(board);
}
if(result.Count==0)throw new InvalidDataException("请至少保留一个清单");
return result;
}
void LoadData(){
if(File.Exists(path)){baseline=File.ReadAllText(path);data=Decode(baseline);return;}
if(File.Exists(legacy))using(var f=File.OpenRead(legacy))data=(List<Board>)xml.Deserialize(f);
if(data.Count==0)data.Add(new Board{Name="收件箱"});
Save();
}
void Save(){
Directory.CreateDirectory(Path.GetDirectoryName(path));
string next=Encode(data);
using(var guard=File.Open(path+".lock",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None)){
if((File.Exists(path)?File.ReadAllText(path):null)!=baseline)throw new IOException("数据已被外部修改，请重新载入后再操作。");
File.WriteAllText(path+".tmp",next);
if(File.Exists(path))File.Replace(path+".tmp",path,path+".bak");else File.Move(path+".tmp",path);
baseline=next;
}
}
void Reload(){
try{
string fresh=File.ReadAllText(path);if(fresh==baseline)return;
var list=Decode(fresh);var id=current.Id;data=list;baseline=fresh;history.Clear();
boards.ItemsSource=data;Select(data.FirstOrDefault(b=>b.Id==id)??data[0]);
Get<TextBlock>("status").Text="已同步外部更新";
}catch(Exception){Get<TextBlock>("status").Text="外部文件无法读取，请检查 JSON";}
}
void Refresh(){
boards.Items.Refresh();
Get<TextBlock>("heading").Text=current.Name;
int n=current.Items.Count,k=current.Items.Count(x=>x.Done);
Get<TextBlock>("stats").Text=String.Format("共 {0} 项    /    进行中 {1}    /    完成 {2}",n,current.Items.Count(x=>x.Active),k);
Get<ProgressBar>("bar").Value=n==0?0:100.0*k/n;
var rows=current.Items.Where(x=>x.Title.IndexOf(search.Text.Trim(),StringComparison.OrdinalIgnoreCase)>=0).OrderByDescending(x=>x.Star).ToLookup(x=>x.Done?2:x.Active?1:0);
Get<ColumnDefinition>("last").Width=Get<CheckBox>("hide").IsChecked==true?new GridLength(0):new GridLength(1,GridUnitType.Star);
for(int i=0;i<3;i++){
var group=rows[i].ToList();lanes[i].ItemsSource=group;
Get<TextBlock>("count"+i).Text=group.Count.ToString();
Get<TextBlock>("empty"+i).Text=group.Count>0?"":search.Text.Trim().Length>0?"没有匹配项":new[]{"暂无待办","点击「开始」移入","暂无已完成事项"}[i];
}
SyncNote();
Get<Button>("undo").Visibility=history.Count>0?Visibility.Visible:Visibility.Collapsed;
Get<Button>("remove").IsEnabled=data.Count>1;
}
void Changed(){
Refresh();
try{Save();Get<TextBlock>("status").Text="已保存到本机";}catch(Exception e){Reload();MessageBox.Show("操作未保存。\n"+e.Message);}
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
if(c.Name=="done"){x.Done=!x.Done;x.Active=false;}else if(c.Name=="move"){x.Done=false;x.Active=!x.Active;}
else if(c.Name=="pin")x.Star=!x.Star;
else if(c.Name=="del"){var b=current;int i=b.Items.IndexOf(x);b.Items.Remove(x);history.Push(delegate{b.Items.Insert(i,x);Select(b);});}
else return;Changed();
}
void Undo(){if(history.Count>0){history.Pop()();Changed();}}
Window note;
ListBox mini;
TextBox quick;
bool quitting;
string prefs {get{return legacy+".desktop";}}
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
note=(Window)XamlReader.Parse(@"<Window xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' Title='Pinbit · 桌面便签' Width='320' Height='440' WindowStyle='None' ResizeMode='NoResize' ShowInTaskbar='False' FontFamily='Microsoft YaHei UI' FontSize='13' Background='#F7F5FF'>
<Border BorderBrush='#BAC4E8' BorderThickness='1'><DockPanel>
<Border Name='handle' DockPanel.Dock='Top' Background='#302654' Padding='12,10' Cursor='SizeAll'><DockPanel><Image Name='miniBrand' Width='24' Height='24' Margin='0,0,8,0'/>
<Button DockPanel.Dock='Right' Name='dismiss' Padding='7,2' Background='Transparent' Foreground='White' ToolTip='关闭便签，返回主窗口'>×</Button>
<Button DockPanel.Dock='Right' Name='open' Padding='7,2' Background='#514477' Foreground='White'>主窗口</Button>
<TextBlock Name='title' Foreground='White' FontWeight='Bold' VerticalAlignment='Center' TextTrimming='CharacterEllipsis'/></DockPanel></Border>
<DockPanel DockPanel.Dock='Bottom' Margin='12,5,12,10'><CheckBox Name='above' DockPanel.Dock='Right'>始终置顶</CheckBox><TextBlock Foreground='#657294'>仅显示未完成事项</TextBlock></DockPanel>
<DockPanel DockPanel.Dock='Top' Margin='10'><Button Name='plus' DockPanel.Dock='Right' Background='#5364DB' Foreground='White'>＋</Button><Grid><TextBox Name='quick'/><TextBlock Name='placeholder' VerticalAlignment='Center' Margin='10,0' Foreground='#8691AC' IsHitTestVisible='False'>添加待办</TextBlock></Grid></DockPanel>
<Grid Margin='6,0'><TextBlock Name='clear' VerticalAlignment='Center' HorizontalAlignment='Center' Foreground='#657294'>暂无待办</TextBlock><ListBox Name='mini'/></Grid>
</DockPanel></Border></Window>");
note.Resources=w.Resources;((Image)note.FindName("miniBrand")).Source=w.Icon;note.Icon=w.Icon;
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
if(test){Directory.CreateDirectory("work");path=Path.Combine(Environment.CurrentDirectory,"work",Guid.NewGuid()+".json");}LoadData();w=(Window)XamlReader.Parse(ui);w.Icon=System.Windows.Media.Imaging.BitmapFrame.Create(System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("pinbit.png"));Get<Image>("brand").Source=w.Icon;boards=Get<ListBox>("boards");tasks=Get<ListBox>("tasks");input=Get<TextBox>("input");search=Get<TextBox>("search");
boards.ItemsSource=data;
lanes=new[]{tasks,Get<ListBox>("active"),Get<ListBox>("finished")};foreach(var lane in lanes){lane.ItemTemplate=(DataTemplate)w.Resources["card"];lane.AddHandler(Button.ClickEvent,new RoutedEventHandler(Row));}boards.SelectionChanged+=delegate{var b=boards.SelectedItem as Board;if(b!=null&&current!=b){current=b;search.Clear();Refresh();}};
Select(data[0]);Get<TextBlock>("status").Text="本机自动保存   ·   Ctrl+N 新建清单";
Click("create",()=>Edit(true));Click("rename",()=>Edit(false));Click("remove",Remove);Click("add",Add);Click("undo",Undo);
Get<CheckBox>("hide").Click+=delegate{Refresh();};search.TextChanged+=delegate{Refresh();};
input.TextChanged+=delegate{Get<TextBlock>("hint").Visibility=input.Text.Length==0?Visibility.Visible:Visibility.Hidden;};
input.KeyDown+=(s,e)=>{if(e.Key==Key.Enter)Add();};

w.PreviewKeyDown+=(s,e)=>{if(Keyboard.Modifiers==ModifierKeys.Control){if(e.Key==Key.N)Edit(true);if(e.Key==Key.F){search.Focus();search.SelectAll();}}if(e.Key==Key.Escape){search.Clear();input.Focus();}};
SetupNote(test);if(!test){w.Activated+=delegate{Reload();};note.Activated+=delegate{Reload();};}if(test){var second=new Board{Name="学习"};data.Add(second);Select(second);quick.Text="测试";((Button)note.FindName("plus")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));note.Measure(new Size(320,390));note.Arrange(new Rect(0,0,320,390));note.UpdateLayout();if(mini.Items.Count!=1)throw new Exception("widget");w.Measure(new Size(850,600));w.Arrange(new Rect(0,0,850,600));w.UpdateLayout();if(tasks.Items.Count==0||!File.Exists(path))throw new Exception("test");var item=current.Items[0];foreach(string id in new[]{"move","pin","done","del"}){var btn=new Button{Name=id,DataContext=item};Row(btn,new RoutedEventArgs(Button.ClickEvent,btn));if(id=="move"&&(!item.Active||lanes[1].Items.Count!=1||!Decode(File.ReadAllText(path)).Last().Items[0].Active))throw new Exception("progress");}if(!item.Done||!item.Star||tasks.Items.Count!=0)throw new Exception("actions");Undo();if(mini.Items.Count!=0||lanes[2].Items.Count!=1||current!=second)throw new Exception("undo");search.Text="abc";if(lanes[2].Items.Count!=0)throw new Exception("search");Select(data[0]);if(current==second)throw new Exception("switch");if(Decode(File.ReadAllText(path)).Last().Items.Count!=1)throw new Exception("save");var external=Decode(baseline);external.Last().Items[0].Title="插件更新";File.WriteAllText(path,Encode(external));try{Save();throw new Exception("conflict");}catch(IOException){}Reload();if(data.Last().Items[0].Title!="插件更新")throw new Exception("reload");try{Decode(baseline.Replace("done","bad"));throw new Exception("validation");}catch(InvalidDataException){}w.Opacity=note.Opacity=0;w.ShowInTaskbar=false;w.Show();ToggleNote();w.Close();if(w.IsVisible||!note.IsVisible)throw new Exception("hide main");ToggleNote();if(!w.IsVisible||note.IsVisible)throw new Exception("restore");w.Close();return;}
w.ContentRendered+=delegate{input.Focus();};new Application().Run(w);
}
[STAThread] static void Main(string[] args){
bool test=args.Contains("--test");bool first;
using(var mutex=new System.Threading.Mutex(true,test?"ShijiTodoTest":"ShijiTodoLocalV1",out first)){
if(!first){MessageBox.Show("Pinbit 已在运行，请从任务栏打开。");return;}
try{new Todo().Run(test);}catch(Exception e){if(test){File.WriteAllText("work/error.txt",e.ToString());Environment.ExitCode=1;}else MessageBox.Show(e.Message,"Pinbit");}
}}
}
