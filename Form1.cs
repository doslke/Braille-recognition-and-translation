using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WordDetect
{
    public partial class Form1 : Form
    {
        private ImageFileManager imageFileManager;
        private string currentImagePath; // 当前显示图片的路径

        public Form1()
        {
            InitializeComponent();
            imageFileManager = new ImageFileManager();
            
            // 设置窗体默认最大化
            this.WindowState = FormWindowState.Maximized;
            
            // 初始化图片列表视图
            InitializeImageListView();
        }
        
        // 识别单张图片的盲文
        
        private void InitializeImageListView()
        {
            // 设置ListView为详细视图模式
            imageListView.View = View.List;
            imageListView.FullRowSelect = true;
            imageListView.GridLines = false;
            imageListView.MultiSelect = false;
            
            // 设置字体大小
            imageListView.Font = new Font(imageListView.Font.FontFamily, 20F);
        }

        // 文件菜单事件处理方法
        private void 新建ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("新建功能暂未实现", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void 打开ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "选择包含图片的文件夹";
                folderDialog.ShowNewFolderButton = false;

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        imageFileManager.LoadImagesFromDirectory(folderDialog.SelectedPath);
                        int imageCount = imageFileManager.ImageCount;
                        
                        if (imageCount > 0)
                        {
                            // 填充图片列表
                            PopulateImageList();
                            
                            // 显示第一张图片
                            string firstImagePath = imageFileManager.GetImagePath(0);
                            if (!string.IsNullOrEmpty(firstImagePath) && System.IO.File.Exists(firstImagePath))
                            {
                                Image image = Image.FromFile(firstImagePath);
                                imageDisplayControl.CurrentImage = image;
                                currentImagePath = firstImagePath; // 更新当前图片路径
                            }
                            
                            MessageBox.Show($"成功加载 {imageCount} 张图片", "加载完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Text = $"WordDetect - {folderDialog.SelectedPath} ({imageCount} 张图片)";
                        }
                        else
                        {
                            MessageBox.Show("所选文件夹中没有找到支持的图片文件", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"加载图片时发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void 保存ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("保存功能暂未实现", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void 另存为ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "所有文件|*.*|文本文件|*.txt";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show($"另存为文件: {saveFileDialog.FileName}", "文件", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void 退出ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要退出程序吗？", "退出", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // 编辑菜单事件处理方法
        private void 撤销ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("撤销操作功能", "编辑", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void 重做ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("重做操作功能", "编辑", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void 复制ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // 检查是否有选中的文本框内容
                if (detectionTextBox.Focused && !string.IsNullOrEmpty(detectionTextBox.SelectedText))
                {
                    Clipboard.SetText(detectionTextBox.SelectedText);
                    MessageBox.Show("已复制选中的检测文本到剪贴板", "复制", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (translationTextBox.Focused && !string.IsNullOrEmpty(translationTextBox.SelectedText))
                {
                    Clipboard.SetText(translationTextBox.SelectedText);
                    MessageBox.Show("已复制选中的翻译文本到剪贴板", "复制", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (detectionTextBox.Focused && !string.IsNullOrEmpty(detectionTextBox.Text))
                {
                    Clipboard.SetText(detectionTextBox.Text);
                    MessageBox.Show("已复制检测文本到剪贴板", "复制", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (translationTextBox.Focused && !string.IsNullOrEmpty(translationTextBox.Text))
                {
                    Clipboard.SetText(translationTextBox.Text);
                    MessageBox.Show("已复制翻译文本到剪贴板", "复制", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (imageDisplayControl.CurrentImage != null)
                {
                    // 复制当前显示的图片
                    Clipboard.SetImage(imageDisplayControl.CurrentImage);
                    MessageBox.Show("已复制当前图片到剪贴板", "复制", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("没有可复制的内容", "复制", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"复制失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void 清空ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 确认对话框
            DialogResult result = MessageBox.Show("确定要清空所有图片和文本内容吗？", "确认清空", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                try
                {
                    // 清空图片列表
                    imageFileManager.Clear();
                    
                    // 清空ListView
                    imageListView.Items.Clear();
                    
                    // 清空图片显示控件
                     imageDisplayControl.CurrentImage = null;
                     imageDisplayControl.ClearDetectionPoints();
                    
                    // 清空文本框内容
                    detectionTextBox.Clear();
                    translationTextBox.Clear();
                    
                    // 重置当前图片路径
                    currentImagePath = string.Empty;
                    
                    MessageBox.Show("清空操作完成", "清空", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"清空操作失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
        // 图片列表相关方法
        private void PopulateImageList()
        {
            imageListView.Items.Clear();
            
            for (int i = 0; i < imageFileManager.ImageCount; i++)
            {
                string imagePath = imageFileManager.GetImagePath(i);
                string fileName = System.IO.Path.GetFileName(imagePath);
                
                ListViewItem item = new ListViewItem(fileName);
                item.Tag = i; // 存储图片索引
                
                imageListView.Items.Add(item);
            }
        }
        
        // ListView事件处理方法
        private void imageListView_DoubleClick(object sender, EventArgs e)
        {
            if (imageListView.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = imageListView.SelectedItems[0];
                int imageIndex = (int)selectedItem.Tag;
                OpenImageByIndex(imageIndex);
            }
        }
        
        private void openImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (imageListView.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = imageListView.SelectedItems[0];
                int imageIndex = (int)selectedItem.Tag;
                OpenImageByIndex(imageIndex);
            }
        }
        
        private void deleteImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (imageListView.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = imageListView.SelectedItems[0];
                int imageIndex = (int)selectedItem.Tag;
                
                if (MessageBox.Show($"确定要从列表中删除 \"{selectedItem.Text}\" 吗？", "确认删除", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // 从ImageFileManager中删除
                    imageFileManager.RemoveImageAt(imageIndex);
                    
                    // 重新填充列表
                    PopulateImageList();
                    
                    // 更新窗体标题
                    this.Text = $"WordDetect - {imageFileManager.CurrentDirectory} ({imageFileManager.ImageCount} 张图片)";
                }
            }
        }
        
        private void OpenImageByIndex(int index)
        {
            try
            {
                string imagePath = imageFileManager.GetImagePath(index);
                if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
                {
                    Image image = Image.FromFile(imagePath);
                    imageDisplayControl.CurrentImage = image;
                    currentImagePath = imagePath; // 更新当前图片路径
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打开图片时发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private List<string> returnPages(String cImagePath)
        {
            HObject ho_Image, ho_Gray = null, ho_Region;
            HObject ho_RegionOpen, ho_ConnRegions, ho_RegionSelected;
            HObject ho_RegionClosed, ho_RegionClosed2, ho_ImageRot;
            HObject ho_Region2, ho_RegionOpen2, ho_ConnRegions2, ho_RegionSelected2;
            HObject ho_RegionClosed3, ho_RegionClosed4, ho_Crosses;

            // Local control variables 
            HTuple hv_Phi = new HTuple(), hv_Area = new HTuple();
            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_Gray);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionOpen);
            HOperatorSet.GenEmptyObj(out ho_ConnRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionSelected);
            HOperatorSet.GenEmptyObj(out ho_RegionClosed);
            HOperatorSet.GenEmptyObj(out ho_RegionClosed2);
            HOperatorSet.GenEmptyObj(out ho_ImageRot);
            HOperatorSet.GenEmptyObj(out ho_Region2);
            HOperatorSet.GenEmptyObj(out ho_RegionOpen2);
            HOperatorSet.GenEmptyObj(out ho_ConnRegions2);
            HOperatorSet.GenEmptyObj(out ho_RegionSelected2);
            HOperatorSet.GenEmptyObj(out ho_RegionClosed3);
            HOperatorSet.GenEmptyObj(out ho_RegionClosed4);
            HOperatorSet.GenEmptyObj(out ho_Crosses);
            ho_Image.Dispose();
            HOperatorSet.ReadImage(out ho_Image, cImagePath);
            ho_Gray.Dispose();
            ho_Gray = new HObject(ho_Image);

            //1. 阈值分割
            ho_Region.Dispose();
            HOperatorSet.Threshold(ho_Gray, out ho_Region, 120, 255);

            //2. 分离粘连点
            ho_RegionOpen.Dispose();
            HOperatorSet.OpeningCircle(ho_Region, out ho_RegionOpen, 2.5);

            //3. 连接为独立区域
            ho_ConnRegions.Dispose();
            HOperatorSet.Connection(ho_RegionOpen, out ho_ConnRegions);

            //4. 去掉面积太小的块，比如小于 50 像素
            ho_RegionSelected.Dispose();
            HOperatorSet.SelectShape(ho_ConnRegions, out ho_RegionSelected, "area", "and",
                50, 99999);

            //5. (可选) 合并碎片
            ho_RegionClosed.Dispose();
            HOperatorSet.ClosingCircle(ho_RegionSelected, out ho_RegionClosed, 3.5);
            ho_RegionClosed2.Dispose();
            HOperatorSet.SelectShape(ho_RegionClosed, out ho_RegionClosed2, "area", "and",
                1100, 99999);

            //-------------------------
            //🔹 6. 计算整体方向并旋正
            hv_Phi.Dispose();
            HOperatorSet.OrientationRegion(ho_RegionClosed2, out hv_Phi);
            ho_ImageRot.Dispose();
            HOperatorSet.RotateImage(ho_Gray, out ho_ImageRot, 2.5, "constant");

            //重新基于旋正图像处理（推荐！）
            ho_Region2.Dispose();
            HOperatorSet.Threshold(ho_ImageRot, out ho_Region2, 100, 255);
            ho_RegionOpen2.Dispose();
            HOperatorSet.OpeningCircle(ho_Region2, out ho_RegionOpen2, 2.5);
            ho_ConnRegions2.Dispose();
            HOperatorSet.Connection(ho_RegionOpen2, out ho_ConnRegions2);
            ho_RegionSelected2.Dispose();
            HOperatorSet.SelectShape(ho_ConnRegions2, out ho_RegionSelected2, "area", "and",
                50, 99999);
            ho_RegionClosed3.Dispose();
            HOperatorSet.ClosingCircle(ho_RegionSelected2, out ho_RegionClosed3, 3.5);
            ho_RegionClosed4.Dispose();
            HOperatorSet.SelectShape(ho_RegionClosed3, out ho_RegionClosed4, "area", "and",
                1100, 99999);

            //7. 提取中心点
            hv_Area.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
            HOperatorSet.AreaCenter(ho_RegionClosed4, out hv_Area, out hv_Row, out hv_Column);

            



            HOperatorSet.GenCrossContourXld(out ho_Crosses, hv_Row, hv_Column, 20, 0.785398);

            if (HDevWindowStack.IsOpen())
            {
                HOperatorSet.SetColor(HDevWindowStack.GetActive(), "green");
            }
            if (HDevWindowStack.IsOpen())
            {
                HOperatorSet.DispObj(ho_Crosses, HDevWindowStack.GetActive());
            }
            ho_Crosses.Dispose();

            ho_Image.Dispose();
            ho_Gray.Dispose();
            ho_Region.Dispose();
            ho_RegionOpen.Dispose();
            ho_ConnRegions.Dispose();
            ho_RegionSelected.Dispose();
            ho_RegionClosed.Dispose();
            ho_RegionClosed2.Dispose();
            ho_ImageRot.Dispose();
            ho_Region2.Dispose();
            ho_RegionOpen2.Dispose();
            ho_ConnRegions2.Dispose();
            ho_RegionSelected2.Dispose();
            ho_RegionClosed3.Dispose();
            ho_RegionClosed4.Dispose();
            ho_Crosses.Dispose();

            hv_Phi.Dispose();
            hv_Area.Dispose();
            hv_Row.Dispose();
            hv_Column.Dispose();

            int imageWidth = 1470;
            int imageHeight = 1915;
            int cols = 12;
            int rows = 15;

            // 生成 15x12 的格子矩阵（格子值为点索引）【根据像素值和点个数）
            int[,] gridMatrix = GridMapper.MapHTuplePointsToGrid_byPixel(hv_Row, hv_Column, imageWidth, imageHeight, cols, rows);


            // 根据坐标的行列最大值
            int[,] Matrix = GridMapper.MapHTuplePointsToGrid(hv_Row, hv_Column, cols, rows, true);

            // 输出整个 15x12 矩阵
            Console.WriteLine("==== 原始 15x12 矩阵(矩阵) ====");
            for (int r = 0; r < Matrix.GetLength(0); r++)
            {
                for (int c = 0; c < Matrix.GetLength(1); c++)
                {
                    Console.Write(Matrix[r, c].ToString().PadLeft(3)); // 每个数占3个字符，方便对齐
                }
                Console.WriteLine();
            }
            Console.WriteLine("========================");

            Console.WriteLine("==== 原始 15x12 矩阵(像素） ====");
            for (int r = 0; r < gridMatrix.GetLength(0); r++)
            {
                for (int c = 0; c < gridMatrix.GetLength(1); c++)
                {
                    Console.Write(gridMatrix[r, c].ToString().PadLeft(3)); // 每个数占3个字符，方便对齐
                }
                Console.WriteLine();
            }
            Console.WriteLine("========================");

            // 2、调用拆分方法
            List<string> blocks = GridMapper.SplitMatrixToStrings(gridMatrix);
            List<string> blocks1 = GridMapper.SplitMatrixToStrings(Matrix);



            // 输出拆分结果
            Console.WriteLine("==== 拆分后的字符串（像素） ====");
            foreach (var block in blocks)
            {
                Console.WriteLine(block);
            }
            Console.WriteLine("=======================");

            Console.WriteLine("==== 拆分后的字符串（矩阵）====");
            foreach (var block in blocks1)
            {
                Console.WriteLine(block);
            }
            Console.WriteLine("=======================");
            return blocks1;
            //MessageBox.Show("矩阵已拆分，结果请查看控制台输出！");

        }
        string[,,,] pages = new string[6,6,6,7];
        protected void multidetect()
        {
            List<string> filsNames = new List<string>();
            
            for (int i = 0; i < imageFileManager.ImageCount; i++)
            {
                string imagePath = imageFileManager.GetImagePath(i);
                filsNames.Add(imagePath);
                Console.WriteLine($"图片 {i}: {imagePath}");
            }
            int cnt = 0;
            for(int i = 1; i <= 5; i++)
            {
                for(int j = 1; j <= 5; j++)
                {
                    //Console.WriteLine(cnt);
                    List<string> onePages = returnPages(filsNames[cnt]);
                    cnt++;
                    
                    int cnt1 = 0;
                    for(int k = 1; k <= 5; k++)
                    {
                        for(int l = 1; l <= 6; l++)
                        {
                            pages[i, j, k, l] = onePages[cnt1];
                            cnt1++;
                        }
                    }
                }
            }
            

        }
        protected void translate(string sentence)
        {
            var translator = new BrailleTranslationService("sk-b384c40453e0421d92e030be0cffc601");
            string translatedText = translator.TranslateBrailleToChinese(sentence);
            translationTextBox.Text= translatedText;
        }
        List<string> allWordses=new List<string>();
        string translationResult;
        protected void multiFill()
        {
            multidetect();
            int cnts = 1;
            int relI = 1;
            int relJ = 1;
            int relK = 1;
            int relL = 1;
            int i = 1;
            int j = 1;
            int k = 1;
            int l = 1;
            while (cnts <= 750)
            {
                if (l > 6)
                {
                    j++;
                    l = 1;
                    continue;
                }
                if (j > 5)
                {
                    j = 1;
                    k++;
                    continue;
                }
                if (k > 5)
                {
                    k = 1;
                    i++;
                    j = 1;
                    continue;
                 
                }
                if (i > 5)
                {
                    break;

                }

                allWordses.Add(pages[i,j,k,l]);
                l++;
                cnts++;
            }
            translationResult =GridMapper.BrailleLinesToString(allWordses);
            detectionTextBox.Text = translationResult;
        }
        protected void detect(String cImagePath)
        {
            HObject ho_Image, ho_Gray = null, ho_Region;
            HObject ho_RegionOpen, ho_ConnRegions, ho_RegionSelected;
            HObject ho_RegionClosed, ho_RegionClosed2, ho_ImageRot;
            HObject ho_Region2, ho_RegionOpen2, ho_ConnRegions2, ho_RegionSelected2;
            HObject ho_RegionClosed3, ho_RegionClosed4, ho_Crosses;

            // Local control variables 
            HTuple hv_Phi = new HTuple(), hv_Area = new HTuple();
            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_Gray);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionOpen);
            HOperatorSet.GenEmptyObj(out ho_ConnRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionSelected);
            HOperatorSet.GenEmptyObj(out ho_RegionClosed);
            HOperatorSet.GenEmptyObj(out ho_RegionClosed2);
            HOperatorSet.GenEmptyObj(out ho_ImageRot);
            HOperatorSet.GenEmptyObj(out ho_Region2);
            HOperatorSet.GenEmptyObj(out ho_RegionOpen2);
            HOperatorSet.GenEmptyObj(out ho_ConnRegions2);
            HOperatorSet.GenEmptyObj(out ho_RegionSelected2);
            HOperatorSet.GenEmptyObj(out ho_RegionClosed3);
            HOperatorSet.GenEmptyObj(out ho_RegionClosed4);
            HOperatorSet.GenEmptyObj(out ho_Crosses);
            ho_Image.Dispose();
            HOperatorSet.ReadImage(out ho_Image, cImagePath);
            ho_Gray.Dispose();
            ho_Gray = new HObject(ho_Image);

            //1. 阈值分割
            ho_Region.Dispose();
            HOperatorSet.Threshold(ho_Gray, out ho_Region, 120, 255);

            //2. 分离粘连点
            ho_RegionOpen.Dispose();
            HOperatorSet.OpeningCircle(ho_Region, out ho_RegionOpen, 2.5);

            //3. 连接为独立区域
            ho_ConnRegions.Dispose();
            HOperatorSet.Connection(ho_RegionOpen, out ho_ConnRegions);

            //4. 去掉面积太小的块，比如小于 50 像素
            ho_RegionSelected.Dispose();
            HOperatorSet.SelectShape(ho_ConnRegions, out ho_RegionSelected, "area", "and",
                50, 99999);

            //5. (可选) 合并碎片
            ho_RegionClosed.Dispose();
            HOperatorSet.ClosingCircle(ho_RegionSelected, out ho_RegionClosed, 3.5);
            ho_RegionClosed2.Dispose();
            HOperatorSet.SelectShape(ho_RegionClosed, out ho_RegionClosed2, "area", "and",
                1100, 99999);

            //-------------------------
            //🔹 6. 计算整体方向并旋正
            hv_Phi.Dispose();
            HOperatorSet.OrientationRegion(ho_RegionClosed2, out hv_Phi);
            ho_ImageRot.Dispose();
            HOperatorSet.RotateImage(ho_Gray, out ho_ImageRot, 2.5, "constant");

            //重新基于旋正图像处理（推荐！）
            ho_Region2.Dispose();
            HOperatorSet.Threshold(ho_ImageRot, out ho_Region2, 100, 255);
            ho_RegionOpen2.Dispose();
            HOperatorSet.OpeningCircle(ho_Region2, out ho_RegionOpen2, 2.5);
            ho_ConnRegions2.Dispose();
            HOperatorSet.Connection(ho_RegionOpen2, out ho_ConnRegions2);
            ho_RegionSelected2.Dispose();
            HOperatorSet.SelectShape(ho_ConnRegions2, out ho_RegionSelected2, "area", "and",
                50, 99999);
            ho_RegionClosed3.Dispose();
            HOperatorSet.ClosingCircle(ho_RegionSelected2, out ho_RegionClosed3, 3.5);
            ho_RegionClosed4.Dispose();
            HOperatorSet.SelectShape(ho_RegionClosed3, out ho_RegionClosed4, "area", "and",
                1100, 99999);

            //7. 提取中心点
            hv_Area.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
            HOperatorSet.AreaCenter(ho_RegionClosed4, out hv_Area, out hv_Row, out hv_Column);

            //8. 显示结果
            if (HDevWindowStack.IsOpen())
            {
                HOperatorSet.DispObj(ho_ImageRot, HDevWindowStack.GetActive());
            }

            if (HDevWindowStack.IsOpen())
            {
                HOperatorSet.SetColor(HDevWindowStack.GetActive(), "red");
            }
            if (HDevWindowStack.IsOpen())
            {
                HOperatorSet.DispObj(ho_RegionClosed4, HDevWindowStack.GetActive());
            }
            for (int i = 0; i < hv_Row.Length; i++)
            {
                Console.WriteLine("Point " + i + ":" + "(" + hv_Row[i].D + "," + hv_Column[i].D + ")");  // D 表示 double 型
            }



            HOperatorSet.GenCrossContourXld(out ho_Crosses, hv_Row, hv_Column, 20, 0.785398);
            
            if (HDevWindowStack.IsOpen())
            {
                HOperatorSet.SetColor(HDevWindowStack.GetActive(), "green");
            }
            if (HDevWindowStack.IsOpen())
            {
                HOperatorSet.DispObj(ho_Crosses, HDevWindowStack.GetActive());
            }
            ho_Crosses.Dispose();

            ho_Image.Dispose();
            ho_Gray.Dispose();
            ho_Region.Dispose();
            ho_RegionOpen.Dispose();
            ho_ConnRegions.Dispose();
            ho_RegionSelected.Dispose();
            ho_RegionClosed.Dispose();
            ho_RegionClosed2.Dispose();
            ho_ImageRot.Dispose();
            ho_Region2.Dispose();
            ho_RegionOpen2.Dispose();
            ho_ConnRegions2.Dispose();
            ho_RegionSelected2.Dispose();
            ho_RegionClosed3.Dispose();
            ho_RegionClosed4.Dispose();
            ho_Crosses.Dispose();

            hv_Phi.Dispose();
            hv_Area.Dispose();
            hv_Row.Dispose();
            hv_Column.Dispose();

            int imageWidth = 1470;
            int imageHeight = 1915;
            int cols = 12;
            int rows = 15;

            // 生成 15x12 的格子矩阵（格子值为点索引）【根据像素值和点个数）
            int[,] gridMatrix = GridMapper.MapHTuplePointsToGrid_byPixel(hv_Row, hv_Column, imageWidth, imageHeight, cols, rows);


            // 根据坐标的行列最大值
            int[,] Matrix = GridMapper.MapHTuplePointsToGrid(hv_Row, hv_Column, cols, rows, true);

            // 输出整个 15x12 矩阵
            Console.WriteLine("==== 原始 15x12 矩阵(矩阵) ====");
            for (int r = 0; r < Matrix.GetLength(0); r++)
            {
                for (int c = 0; c < Matrix.GetLength(1); c++)
                {
                    Console.Write(Matrix[r, c].ToString().PadLeft(3)); // 每个数占3个字符，方便对齐
                }
                Console.WriteLine();
            }
            Console.WriteLine("========================");

            Console.WriteLine("==== 原始 15x12 矩阵(像素） ====");
            for (int r = 0; r < gridMatrix.GetLength(0); r++)
            {
                for (int c = 0; c < gridMatrix.GetLength(1); c++)
                {
                    Console.Write(gridMatrix[r, c].ToString().PadLeft(3)); // 每个数占3个字符，方便对齐
                }
                Console.WriteLine();
            }
            Console.WriteLine("========================");

            // 2、调用拆分方法
            List<string> blocks = GridMapper.SplitMatrixToStrings(gridMatrix);
            List<string> blocks1 = GridMapper.SplitMatrixToStrings(Matrix);



            // 输出拆分结果
            Console.WriteLine("==== 拆分后的字符串（像素） ====");
            foreach (var block in blocks)
            {
                Console.WriteLine(block);
            }
            Console.WriteLine("=======================");

            Console.WriteLine("==== 拆分后的字符串（矩阵）====");
            foreach (var block in blocks1)
            {
                Console.WriteLine(block);
            }
            Console.WriteLine("=======================");
            string result = GridMapper.BrailleLinesToString(blocks);

            // 将结果显示在检测内容文本框中
            detectionTextBox.Text = result;

            // 在图像显示控件上绘制检测到的点
            imageDisplayControl.SetDetectionPoints(hv_Row, hv_Column);

            // 同时保存到文件
            System.IO.File.WriteAllText("result.txt", result, Encoding.UTF8);
            MessageBox.Show("盲文识别完成，结果已显示在检测内容文本框中，检测点已在图像上标出");
            //MessageBox.Show("矩阵已拆分，结果请查看控制台输出！");

        }
        // 功能按钮事件处理方法
        private void recognizeSingleButton_Click(object sender, EventArgs e)
        {
            detect(currentImagePath);
        }
        
        private void stitchRecognizeButton_Click(object sender, EventArgs e)
        {
            multiFill();
            
        }
        protected void readAloud(string sentence)
        {
            try
            {
                Console.WriteLine($"开始朗读，文本长度: {sentence?.Length ?? 0}");
                Console.WriteLine($"朗读内容: {sentence}");
                
                var translator = new BrailleTranslationService("sk-15016fbf67af4c7abdb7fc2ae6fa42d2");
                translator.StopSpeech();
                translator.SpeakText(translationTextBox.Text);
                
                Console.WriteLine("朗读命令已发送");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"朗读过程中发生错误: {ex.Message}");
                Console.WriteLine($"错误详情: {ex}");
                MessageBox.Show($"朗读失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void translateButton_Click(object sender, EventArgs e)
        {
            translate(translationResult);
        }
        
        private void readAloudButton_Click(object sender, EventArgs e)
        {
            // 检查 translationResult 是否有内容
            if (string.IsNullOrEmpty(translationResult))
            {
                MessageBox.Show("请先进行识别或翻译操作，获取要朗读的文本", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            Console.WriteLine($"准备朗读内容: {translationResult}");
            readAloud(translationResult);
        }

        private void imageListView_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
