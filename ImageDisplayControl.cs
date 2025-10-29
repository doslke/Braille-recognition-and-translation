using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using HalconDotNet;

namespace WordDetect
{
    public partial class ImageDisplayControl : UserControl
    {
        private Image currentImage;
        private float zoomFactor = 1.0f;
        private PointF imageOffset = new PointF(0, 0);
        private bool isDragging = false;
        private Point lastMousePosition;
        private const float ZOOM_STEP = 0.1f;
        private const float MIN_ZOOM = 0.01f;
        private const float MAX_ZOOM = 50.0f;
        
        // 用于存储要绘制的点
        private List<PointF> detectionPoints = new List<PointF>();

        public ImageDisplayControl()
        {
            InitializeComponent();
            SetStyle(ControlStyles.AllPaintingInWmPaint | 
                     ControlStyles.UserPaint | 
                     ControlStyles.DoubleBuffer | 
                     ControlStyles.ResizeRedraw, true);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // ImageDisplayControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Name = "ImageDisplayControl";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ImageDisplayControl_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ImageDisplayControl_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ImageDisplayControl_MouseUp);
            this.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.ImageDisplayControl_MouseWheel);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.ImageDisplayControl_Paint);
            this.ResumeLayout(false);
        }

        public Image CurrentImage
        {
            get { return currentImage; }
            set
            {
                currentImage = value;
                if (currentImage != null)
                {
                    FitImageToControl();
                }
                Invalidate();
            }
        }

        // 设置检测点的方法
        public void SetDetectionPoints(HTuple hv_Row, HTuple hv_Column)
        {
            detectionPoints.Clear();
            
            if (hv_Row != null && hv_Column != null && hv_Row.Length == hv_Column.Length)
            {
                for (int i = 0; i < hv_Row.Length; i++)
                {
                    float x = (float)hv_Column[i].D;
                    float y = (float)hv_Row[i].D;
                    detectionPoints.Add(new PointF(x, y));
                }
            }
            
            Invalidate(); // 重新绘制
        }

        // 清除检测点
        public void ClearDetectionPoints()
        {
            detectionPoints.Clear();
            Invalidate();
        }

        private void FitImageToControl()
        {
            if (currentImage == null) return;

            float scaleX = (float)this.Width / currentImage.Width;
            float scaleY = (float)this.Height / currentImage.Height;
            zoomFactor = Math.Min(scaleX, scaleY);

            // 居中显示
            float scaledWidth = currentImage.Width * zoomFactor;
            float scaledHeight = currentImage.Height * zoomFactor;
            imageOffset.X = (this.Width - scaledWidth) / 2;
            imageOffset.Y = (this.Height - scaledHeight) / 2;
        }

        private void ImageDisplayControl_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(this.BackColor);

            if (currentImage == null) return;

            e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;

            float scaledWidth = currentImage.Width * zoomFactor;
            float scaledHeight = currentImage.Height * zoomFactor;

            RectangleF destRect = new RectangleF(
                imageOffset.X,
                imageOffset.Y,
                scaledWidth,
                scaledHeight);

            e.Graphics.DrawImage(currentImage, destRect);

            // 绘制检测点
            if (detectionPoints.Count > 0)
            {
                using (Brush redBrush = new SolidBrush(Color.Red))
                {
                    foreach (PointF point in detectionPoints)
                    {
                        // 将图像坐标转换为控件坐标
                        float screenX = imageOffset.X + point.X * zoomFactor;
                        float screenY = imageOffset.Y + point.Y * zoomFactor;
                        
                        // 绘制红色圆点，大小根据缩放比例调整
                        float pointSize = Math.Max(4, 8 * zoomFactor);
                        e.Graphics.FillEllipse(redBrush, 
                            screenX - pointSize / 2, 
                            screenY - pointSize / 2, 
                            pointSize, 
                            pointSize);
                    }
                }
            }
        }

        private void ImageDisplayControl_MouseWheel(object sender, MouseEventArgs e)
        {
            if (currentImage == null) return;

            float oldZoom = zoomFactor;
            
            // 固定的缩放步长，不受当前缩放比例影响
            if (e.Delta > 0)
            {
                zoomFactor += ZOOM_STEP;
            }
            else
            {
                zoomFactor -= ZOOM_STEP;
            }

            // 限制缩放范围
            zoomFactor = Math.Max(MIN_ZOOM, Math.Min(MAX_ZOOM, zoomFactor));

            if (Math.Abs(zoomFactor - oldZoom) > 0.001f)
            {
                // 以鼠标位置为中心进行缩放
                PointF mousePos = new PointF(e.X, e.Y);
                
                // 计算鼠标在图像中的相对位置
                float imageMouseX = (mousePos.X - imageOffset.X) / oldZoom;
                float imageMouseY = (mousePos.Y - imageOffset.Y) / oldZoom;
                
                // 重新计算偏移量，使鼠标位置保持不变
                imageOffset.X = mousePos.X - imageMouseX * zoomFactor;
                imageOffset.Y = mousePos.Y - imageMouseY * zoomFactor;
                
                Invalidate();
            }
        }

        private void ImageDisplayControl_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && currentImage != null)
            {
                isDragging = true;
                lastMousePosition = e.Location;
                this.Cursor = Cursors.Hand;
            }
        }

        private void ImageDisplayControl_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging && currentImage != null)
            {
                float deltaX = e.X - lastMousePosition.X;
                float deltaY = e.Y - lastMousePosition.Y;

                imageOffset.X += deltaX;
                imageOffset.Y += deltaY;

                lastMousePosition = e.Location;
                Invalidate();
            }
        }

        private void ImageDisplayControl_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
                this.Cursor = Cursors.Default;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (currentImage != null)
            {
                // 保持当前缩放比例，只调整位置
                Invalidate();
            }
        }
    }
}