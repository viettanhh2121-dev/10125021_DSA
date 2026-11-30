# xác định input/output
~~~
Input (Đầu vào):Một mảng số nguyên "nums" gồm n phần tử chưa được sắp xếp 
Ví dụ: "nums = [5, 2, 4, 1, 3]"
Output (Đầu ra): Trả về mảng `nums` sau khi đã được sắp xếp theo thứ tự tăng dần
Ví dụ: "[1, 2, 3, 4, 5]"
Ràng buộc bài toán:Không sử dụng các hàm sắp xếp có sẵn của ngôn ngữ (như `Array.Sort()`)



~~~

# Xác định giải thuật
~~~
Giải thuật sử dụng:Merge Sort (Sắp xếp trộn)
Ý tưởng hoạt động:
  Thuật toán áp dụng kỹ thuật Chia để trị (Divide and Conquer)gồm 2 giai đoạn chính:
  1.Chia (Divide): Tìm vị trí ở giữa để chia mảng ban đầu thành 2 nửa trái và phải. Tiếp tục chia đôi đệ quy như vậy cho đến khi mỗi mảng con chỉ còn đúng 1 phần tử (một phần tử đứng một mình thì coi như đã sắp xếp xong).
  2.Trộn (Merge): Ghép từng cặp mảng con đã có thứ tự lại với nhau. Khi ghép, ta so sánh phần tử đầu tiên của hai mảng con, số nào nhỏ hơn thì lấy đưa vào mảng kết quả trước. Lặp lại cho đến khi gộp hết các phần tử thành mảng hoàn chỉnh.
  Đánh giá độ phức tạp:
  Thời gian: O(n \log n) trong mọi trường hợp (tốt nhất, trung bình và xấu nhất), đáp ứng tốt yêu cầu của đề bài với mảng lên tới 50.000 phần tử.
  Không gian bộ nhớ:O(n) do cần tạo thêm mảng tạm để lưu dữ liệu trong quá trình trộn.
~~~





# Viết mã giả
~~~
Hàm SelectionSort(mảng a):
    n = độ_dài(a)
    Lặp i từ 0 đến n - 2:
        min = i    // Giả sử phần tử ở vị trí i đang là nhỏ nhất
        Lặp j từ i + 1 đến n - 1:
            Nếu a[j] < a[min] thì:
                min = j
        Nếu min != i thì:
            temp = a[i]
            a[i] = a[min]
            a[min] = temp
~~~






# Viết demo cho 1 array ít nhất 5 phần tử










# Viết mã chạy được chương trình
~~~
or (int i = 0; i < a.Length - 1; i++)
{
    int min = i;                         

    for (int j = i + 1; j < a.Length; j++)
        if (a[j] < a[min])
            min = j;

    if (min != i)                        
    {
        int temp = a[i];
        a[i] = a[min];
        a[min] = temp;
    }
}




~~~