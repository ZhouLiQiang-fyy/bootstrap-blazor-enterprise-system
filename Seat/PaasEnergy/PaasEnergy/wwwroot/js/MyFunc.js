window.downloadFile = function downloadFile(url, fileName) {
    const a = document.createElement('a');
    a.href = url;
    a.download = fileName;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
}

window.downloadFiles = function downloadFiles(urls, fileNames) {
    urls.forEach((url, index) => {
        const fileName = fileNames[index];

        //设置延迟，防止冲突
        setTimeout(() => {
            downloadFile(url, fileName);
        }, index * 500);
    });
}

window.downloadFileFromFileBytes = function downloadFileFromFileBytes(fileName, fileBytes) {
    // 将文件字节转换为 Blob
    const blob = new Blob([new Uint8Array(fileBytes)], { type: "application/octet-stream" });
    const url = URL.createObjectURL(blob);

    // 创建下载链接并点击触发下载
    const a = document.createElement("a");
    a.href = url;
    a.download = fileName;
    document.body.appendChild(a);
    a.click();

    // 清理 URL 和元素
    URL.revokeObjectURL(url);
    document.body.removeChild(a);
}