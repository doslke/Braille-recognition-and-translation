using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace WordDetect
{
    /// <summary>
    /// 图片文件管理类，用于保存和管理目录中的图片文件路径
    /// </summary>
    public class ImageFileManager
    {
        private List<string> _imageFilePaths;
        private string _currentDirectory;

        // 支持的图片文件扩展名
        private readonly string[] _supportedExtensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tiff", ".tif", ".webp" };

        public ImageFileManager()
        {
            _imageFilePaths = new List<string>();
            _currentDirectory = string.Empty;
        }

        /// <summary>
        /// 获取图片文件路径列表
        /// </summary>
        public List<string> ImageFilePaths
        {
            get { return new List<string>(_imageFilePaths); }
        }

        /// <summary>
        /// 获取当前目录路径
        /// </summary>
        public string CurrentDirectory
        {
            get { return _currentDirectory; }
        }

        /// <summary>
        /// 获取图片文件数量
        /// </summary>
        public int ImageCount
        {
            get { return _imageFilePaths.Count; }
        }

        /// <summary>
        /// 加载指定目录中的所有图片文件
        /// </summary>
        /// <param name="directoryPath">目录路径</param>
        /// <returns>成功加载的图片文件数量</returns>
        public int LoadImagesFromDirectory(string directoryPath)
        {
            if (string.IsNullOrEmpty(directoryPath) || !Directory.Exists(directoryPath))
            {
                throw new DirectoryNotFoundException($"目录不存在: {directoryPath}");
            }

            _currentDirectory = directoryPath;
            _imageFilePaths.Clear();

            try
            {
                // 获取目录中的所有文件
                var allFiles = Directory.GetFiles(directoryPath, "*.*", SearchOption.TopDirectoryOnly);

                // 筛选出图片文件
                var imageFiles = allFiles.Where(file => 
                    _supportedExtensions.Contains(Path.GetExtension(file).ToLower()))
                    .OrderBy(file => Path.GetFileName(file))
                    .ToList();

                _imageFilePaths.AddRange(imageFiles);

                return _imageFilePaths.Count;
            }
            catch (Exception ex)
            {
                throw new Exception($"加载图片文件时发生错误: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 清空图片文件列表
        /// </summary>
        public void Clear()
        {
            _imageFilePaths.Clear();
            _currentDirectory = string.Empty;
        }

        /// <summary>
        /// 获取指定索引的图片文件路径
        /// </summary>
        /// <param name="index">索引</param>
        /// <returns>图片文件路径</returns>
        public string GetImagePath(int index)
        {
            if (index < 0 || index >= _imageFilePaths.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "索引超出范围");
            }

            return _imageFilePaths[index];
        }

        /// <summary>
        /// 检查文件是否为支持的图片格式
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>是否为支持的图片格式</returns>
        public bool IsSupportedImageFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return false;

            string extension = Path.GetExtension(filePath).ToLower();
            return _supportedExtensions.Contains(extension);
        }

        /// <summary>
        /// 获取支持的图片格式列表
        /// </summary>
        /// <returns>支持的图片格式数组</returns>
        public string[] GetSupportedExtensions()
        {
            return (string[])_supportedExtensions.Clone();
        }
        
        /// <summary>
        /// 从列表中删除指定索引的图片
        /// </summary>
        /// <param name="index">要删除的图片索引</param>
        public void RemoveImageAt(int index)
        {
            if (index < 0 || index >= _imageFilePaths.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "索引超出范围");
            }
            
            _imageFilePaths.RemoveAt(index);
        }
    }
}