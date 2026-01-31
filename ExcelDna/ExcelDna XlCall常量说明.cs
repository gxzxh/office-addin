public static readonly int xlfCount = 0;
// 工作表函数, 计算包含数字的单元格数量
// object count = XlCall.Excel(XlCall.xlfCount, rangeRef);

public static readonly int xlfIsna = 2;
// 工作表函数, 判断值是否为#N/A错误
// bool isNA = (bool)XlCall.Excel(XlCall.xlfIsna, value);

public static readonly int xlfIserror = 3;
// 工作表函数, 判断值是否为错误值
// bool isError = (bool)XlCall.Excel(XlCall.xlfIserror, value);

public static readonly int xlfSum = 4;
// 工作表函数, 对数值求和
// object sum = XlCall.Excel(XlCall.xlfSum, rangeRef);

public static readonly int xlfAverage = 5;
// 工作表函数, 计算平均值
// object avg = XlCall.Excel(XlCall.xlfAverage, rangeRef);

public static readonly int xlfMin = 6;
// 工作表函数, 获取最小值
// object min = XlCall.Excel(XlCall.xlfMin, rangeRef);

public static readonly int xlfMax = 7;
// 工作表函数, 获取最大值
// object max = XlCall.Excel(XlCall.xlfMax, rangeRef);

public static readonly int xlfRow = 8;
// 工作表函数, 获取行号
// object rowNum = XlCall.Excel(XlCall.xlfRow, reference);

public static readonly int xlfColumn = 9;
// 工作表函数, 获取列号
// object colNum = XlCall.Excel(XlCall.xlfColumn, reference);

public static readonly int xlfNa = 10;
// 工作表函数, 返回#N/A错误
// object naError = XlCall.Excel(XlCall.xlfNa);

public static readonly int xlfNpv = 11;
// 工作表函数, 计算净现值
// object npv = XlCall.Excel(XlCall.xlfNpv, rate, values);

public static readonly int xlfStdev = 12;
// 工作表函数, 计算样本标准差
// object stdev = XlCall.Excel(XlCall.xlfStdev, rangeRef);

public static readonly int xlfDollar = 13;
// 工作表函数, 将数字转换为货币格式文本
// object dollarText = XlCall.Excel(XlCall.xlfDollar, number, decimals);

public static readonly int xlfFixed = 14;
// 工作表函数, 将数字格式化为固定小数位文本
// object fixedText = XlCall.Excel(XlCall.xlfFixed, number, decimals, noCommas);

public static readonly int xlfSin = 15;
// 工作表函数, 计算正弦值
// object sinValue = XlCall.Excel(XlCall.xlfSin, angle);

public static readonly int xlfCos = 16;
// 工作表函数, 计算余弦值
// object cosValue = XlCall.Excel(XlCall.xlfCos, angle);

public static readonly int xlfTan = 17;
// 工作表函数, 计算正切值
// object tanValue = XlCall.Excel(XlCall.xlfTan, angle);

public static readonly int xlfAtan = 18;
// 工作表函数, 计算反正切值
// object atanValue = XlCall.Excel(XlCall.xlfAtan, number);

public static readonly int xlfPi = 19;
// 工作表函数, 返回PI值(π)
// object piValue = XlCall.Excel(XlCall.xlfPi);

public static readonly int xlfSqrt = 20;
// 工作表函数, 计算平方根
// object sqrtValue = XlCall.Excel(XlCall.xlfSqrt, number);
// ... 其余函数继续添加注释

public static readonly int xlfExp = 21;
// 工作表函数, 计算e的n次幂
// object expValue = XlCall.Excel(XlCall.xlfExp, number);

public static readonly int xlfLn = 22;
// 工作表函数, 计算自然对数
// object lnValue = XlCall.Excel(XlCall.xlfLn, number);

public static readonly int xlfLog10 = 23;
// 工作表函数, 计算以10为底的对数
// object log10Value = XlCall.Excel(XlCall.xlfLog10, number);

public static readonly int xlfAbs = 24;
// 工作表函数, 计算绝对值
// object absValue = XlCall.Excel(XlCall.xlfAbs, number);

public static readonly int xlfInt = 25;
// 工作表函数, 向下取整到最接近的整数
// object intValue = XlCall.Excel(XlCall.xlfInt, number);

public static readonly int xlfSign = 26;
// 工作表函数, 返回数字的符号(正数为1,零为0,负数为-1)
// object sign = XlCall.Excel(XlCall.xlfSign, number);

public static readonly int xlfRound = 27;
// 工作表函数, 四舍五入到指定小数位
// object rounded = XlCall.Excel(XlCall.xlfRound, number, numDigits);

public static readonly int xlfLookup = 28;
// 工作表函数, 在向量或数组中查找值
// object result = XlCall.Excel(XlCall.xlfLookup, lookupValue, lookupVector, resultVector);

public static readonly int xlfIndex = 29;
// 工作表函数, 返回指定位置的值
// object value = XlCall.Excel(XlCall.xlfIndex, array, rowNum, colNum);

public static readonly int xlfRept = 30;
// 工作表函数, 重复文本指定次数
// object repeatedText = XlCall.Excel(XlCall.xlfRept, text, numberTimes);

public static readonly int xlfMid = 31;
// 工作表函数, 从文本中提取指定位置和长度的子字符串
// object substring = XlCall.Excel(XlCall.xlfMid, text, startNum, numChars);

public static readonly int xlfLen = 32;
// 工作表函数, 返回文本字符串的字符数
// object length = XlCall.Excel(XlCall.xlfLen, text);

public static readonly int xlfValue = 33;
// 工作表函数, 将文本转换为数值
// object number = XlCall.Excel(XlCall.xlfValue, text);

public static readonly int xlfTrue = 34;
// 工作表函数, 返回逻辑值TRUE
// object trueValue = XlCall.Excel(XlCall.xlfTrue);

public static readonly int xlfFalse = 35;
// 工作表函数, 返回逻辑值FALSE
// object falseValue = XlCall.Excel(XlCall.xlfFalse);

public static readonly int xlfAnd = 36;
// 工作表函数, 逻辑与运算
// object result = XlCall.Excel(XlCall.xlfAnd, logical1, logical2, ...);

public static readonly int xlfOr = 37;
// 工作表函数, 逻辑或运算
// object result = XlCall.Excel(XlCall.xlfOr, logical1, logical2, ...);

public static readonly int xlfNot = 38;
// 工作表函数, 逻辑非运算
// object result = XlCall.Excel(XlCall.xlfNot, logical);

public static readonly int xlfMod = 39;
// 工作表函数, 返回两数相除的余数
// object remainder = XlCall.Excel(XlCall.xlfMod, number, divisor);

public static readonly int xlfDcount = 40;
// 工作表函数, 统计数据库中满足条件的数值单元格数量
// object count = XlCall.Excel(XlCall.xlfDcount, database, field, criteria);

public static readonly int xlfDsum = 41;
// 工作表函数, 对数据库中满足条件的数值求和
// object sum = XlCall.Excel(XlCall.xlfDsum, database, field, criteria);

public static readonly int xlfDaverage = 42;
// 工作表函数, 计算数据库中满足条件的数值平均值
// object avg = XlCall.Excel(XlCall.xlfDaverage, database, field, criteria);

public static readonly int xlfDmin = 43;
// 工作表函数, 返回数据库中满足条件的最小值
// object min = XlCall.Excel(XlCall.xlfDmin, database, field, criteria);

public static readonly int xlfDmax = 44;
// 工作表函数, 返回数据库中满足条件的最大值
// object max = XlCall.Excel(XlCall.xlfDmax, database, field, criteria);

public static readonly int xlfDstdev = 45;
// 工作表函数, 计算数据库中满足条件的样本标准差
// object stdev = XlCall.Excel(XlCall.xlfDstdev, database, field, criteria);

public static readonly int xlfVar = 46;
// 工作表函数, 计算样本方差
// object variance = XlCall.Excel(XlCall.xlfVar, rangeRef);

public static readonly int xlfDvar = 47;
// 工作表函数, 计算数据库中满足条件的样本方差
// object variance = XlCall.Excel(XlCall.xlfDvar, database, field, criteria);

public static readonly int xlfText = 48;
// 工作表函数, 将数值按指定格式转换为文本
// object text = XlCall.Excel(XlCall.xlfText, value, formatText);

public static readonly int xlfLinest = 49;
// 工作表函数, 使用最小二乘法计算线性回归参数
// object coefficients = XlCall.Excel(XlCall.xlfLinest, knownYs, knownXs, const, stats);

public static readonly int xlfTrend = 50;
// 工作表函数, 根据线性趋势返回值
// object trendValues = XlCall.Excel(XlCall.xlfTrend, knownYs, knownXs, newXs, const);

public static readonly int xlfLogest = 51;
// 工作表函数, 计算指数回归的参数
// object coefficients = XlCall.Excel(XlCall.xlfLogest, knownYs, knownXs, const, stats);

public static readonly int xlfGrowth = 52;
// 工作表函数, 根据指数趋势返回值
// object growthValues = XlCall.Excel(XlCall.xlfGrowth, knownYs, knownXs, newXs, const);

public static readonly int xlfGoto = 53;
// 工作表函数, 跳转到指定引用位置
// object gotoResult = XlCall.Excel(XlCall.xlfGoto, reference);

public static readonly int xlfHalt = 54;
// 工作表函数, 停止计算并返回指定值
// object haltResult = XlCall.Excel(XlCall.xlfHalt, value);

public static readonly int xlfPv = 56;
// 工作表函数, 计算投资的现值
// object presentValue = XlCall.Excel(XlCall.xlfPv, rate, nper, pmt, fv, type);

public static readonly int xlfFv = 57;
// 工作表函数, 计算投资的未来值
// object futureValue = XlCall.Excel(XlCall.xlfFv, rate, nper, pmt, pv, type);

public static readonly int xlfNper = 58;
// 工作表函数, 计算投资的期数
// object periods = XlCall.Excel(XlCall.xlfNper, rate, pmt, pv, fv, type);

public static readonly int xlfPmt = 59;
// 工作表函数, 计算贷款的每期付款额
// object payment = XlCall.Excel(XlCall.xlfPmt, rate, nper, pv, fv, type);

public static readonly int xlfRate = 60;
// 工作表函数, 计算每期利率
// object rate = XlCall.Excel(XlCall.xlfRate, nper, pmt, pv, fv, type, guess);

public static readonly int xlfMirr = 61;
// 工作表函数, 计算修正内部收益率
// object mirr = XlCall.Excel(XlCall.xlfMirr, values, financeRate, reinvestRate);
public static readonly int xlfIrr = 62;
// 工作表函数, 计算内部收益率
// object irr = XlCall.Excel(XlCall.xlfIrr, values, guess);

public static readonly int xlfRand = 63;
// 工作表函数, 返回0到1之间的随机数
// object random = XlCall.Excel(XlCall.xlfRand);

public static readonly int xlfMatch = 64;
// 工作表函数, 在数组中查找值的位置
// object position = XlCall.Excel(XlCall.xlfMatch, lookupValue, lookupArray, matchType);

public static readonly int xlfDate = 65;
// 工作表函数, 根据年、月、日创建日期
// object date = XlCall.Excel(XlCall.xlfDate, year, month, day);

public static readonly int xlfTime = 66;
// 工作表函数, 根据时、分、秒创建时间
// object time = XlCall.Excel(XlCall.xlfTime, hour, minute, second);

public static readonly int xlfDay = 67;
// 工作表函数, 返回日期的天数部分(1-31)
// object day = XlCall.Excel(XlCall.xlfDay, date);

public static readonly int xlfMonth = 68;
// 工作表函数, 返回日期的月份部分(1-12)
// object month = XlCall.Excel(XlCall.xlfMonth, date);

public static readonly int xlfYear = 69;
// 工作表函数, 返回日期的年份部分
// object year = XlCall.Excel(XlCall.xlfYear, date);

public static readonly int xlfWeekday = 70;
// 工作表函数, 返回日期是星期几(1-7)
// object weekday = XlCall.Excel(XlCall.xlfWeekday, date, returnType);

public static readonly int xlfHour = 71;
// 工作表函数, 返回时间的小时部分(0-23)
// object hour = XlCall.Excel(XlCall.xlfHour, time);

public static readonly int xlfMinute = 72;
// 工作表函数, 返回时间的分钟部分(0-59)
// object minute = XlCall.Excel(XlCall.xlfMinute, time);

public static readonly int xlfSecond = 73;
// 工作表函数, 返回时间的秒部分(0-59)
// object second = XlCall.Excel(XlCall.xlfSecond, time);

public static readonly int xlfNow = 74;
// 工作表函数, 返回当前日期和时间
// object currentDateTime = XlCall.Excel(XlCall.xlfNow);

public static readonly int xlfAreas = 75;
// 工作表函数, 返回引用中的区域个数
// object areaCount = XlCall.Excel(XlCall.xlfAreas, reference);

public static readonly int xlfRows = 76;
// 工作表函数, 获取区域行数
// object rowCount = XlCall.Excel(XlCall.xlfRows, rangeRef);

public static readonly int xlfColumns = 77;
// 工作表函数, 获取区域列数
// object colCount = XlCall.Excel(XlCall.xlfColumns, rangeRef);

public static readonly int xlfOffset = 78;
// 工作表函数, 从给定引用返回偏移引用
// object offsetRef = XlCall.Excel(XlCall.xlfOffset, reference, rows, cols, height, width);

public static readonly int xlfAbsref = 79;
// 工作表函数, 返回绝对引用
// object absReference = XlCall.Excel(XlCall.xlfAbsref, referenceText, reference);

public static readonly int xlfRelref = 80;
// 工作表函数, 返回相对引用
// object relReference = XlCall.Excel(XlCall.xlfRelref, referenceText, reference);

public static readonly int xlfArgument = 81;
// 工作表函数, 返回调用函数的参数信息
// object argInfo = XlCall.Excel(XlCall.xlfArgument, argNum);

public static readonly int xlfSearch = 82;
// 工作表函数, 不区分大小写查找文本位置
// object position = XlCall.Excel(XlCall.xlfSearch, findText, withinText, startNum);

public static readonly int xlfTranspose = 83;
// 工作表函数, 转置数组或区域
// object transposedArray = XlCall.Excel(XlCall.xlfTranspose, array);

public static readonly int xlfError = 84;
// 工作表函数, 返回指定的错误值
// object errorValue = XlCall.Excel(XlCall.xlfError, errorType);

public static readonly int xlfStep = 85;
// 工作表函数, 单步执行宏
// object stepResult = XlCall.Excel(XlCall.xlfStep);

public static readonly int xlfType = 86;
// 工作表函数, 返回值的数据类型编号
// object typeCode = XlCall.Excel(XlCall.xlfType, value);

public static readonly int xlfEcho = 87;
// 工作表函数, 控制屏幕更新
// object echoState = XlCall.Excel(XlCall.xlfEcho, state);

public static readonly int xlfSetName = 88;
// 工作表函数, 定义或修改名称
// object nameResult = XlCall.Excel(XlCall.xlfSetName, nameText, refersTo, macroType);

public static readonly int xlfCaller = 89;
// 工作表函数, 返回调用者的引用
// object callerRef = XlCall.Excel(XlCall.xlfCaller);

public static readonly int xlfDeref = 90;
// 工作表函数, 取消引用返回实际值
// object derefValue = XlCall.Excel(XlCall.xlfDeref, reference);

public static readonly int xlfWindows = 91;
// 工作表函数, 返回窗口信息数组
// object windowsArray = XlCall.Excel(XlCall.xlfWindows, windowText, typeNum);

public static readonly int xlfSeries = 92;
// 工作表函数, 图表系列相关操作
// object seriesData = XlCall.Excel(XlCall.xlfSeries, seriesRef, nameRef, categories);

public static readonly int xlfDocuments = 93;
// 工作表函数, 返回打开的文档信息
// object documentsArray = XlCall.Excel(XlCall.xlfDocuments, documentText, typeNum);

public static readonly int xlfActiveCell = 94;
// 工作表函数, 返回活动单元格引用
// object activeCellRef = XlCall.Excel(XlCall.xlfActiveCell);

public static readonly int xlfSelection = 95;
// 工作表函数, 返回当前选定区域引用
// object selectionRef = XlCall.Excel(XlCall.xlfSelection);

public static readonly int xlfResult = 96;
// 工作表函数, 设置用户定义函数的显示格式
// object formatResult = XlCall.Excel(XlCall.xlfResult, formatNum);

public static readonly int xlfAtan2 = 97;
// 工作表函数, 计算给定X和Y坐标的反正切值
// object atan2Value = XlCall.Excel(XlCall.xlfAtan2, xNum, yNum);

public static readonly int xlfAsin = 98;
// 工作表函数, 计算反正弦值
// object asinValue = XlCall.Excel(XlCall.xlfAsin, number);

public static readonly int xlfAcos = 99;
// 工作表函数, 计算反余弦值
// object acosValue = XlCall.Excel(XlCall.xlfAcos, number);

public static readonly int xlfChoose = 100;
// 工作表函数, 从值列表中选择值
// object chosenValue = XlCall.Excel(XlCall.xlfChoose, indexNum, value1, value2, ...);

public static readonly int xlfHlookup = 101;
// 工作表函数, 水平查找(在首行查找并在指定行返回值)
// object result = XlCall.Excel(XlCall.xlfHlookup, lookupValue, tableArray, rowIndexNum, rangeLookup);
public static readonly int xlfVlookup = 102;
// 工作表函数, 垂直查找(在首列查找并在指定列返回值)
// object result = XlCall.Excel(XlCall.xlfVlookup, lookupValue, tableArray, colIndexNum, rangeLookup);

public static readonly int xlfLinks = 103;
// 工作表函数, 返回链接信息
// object linksArray = XlCall.Excel(XlCall.xlfLinks, linkType);

public static readonly int xlfInput = 104;
// 工作表函数, 显示输入对话框
// object inputValue = XlCall.Excel(XlCall.xlfInput, message, title, default, type, xPos, yPos);

public static readonly int xlfIsref = 105;
// 工作表函数, 判断是否为引用
// bool isReference = (bool)XlCall.Excel(XlCall.xlfIsref, value);

public static readonly int xlfGetFormula = 106;
// 工作表函数, 获取指定引用的公式
// object formulaText = XlCall.Excel(XlCall.xlfGetFormula, reference);

public static readonly int xlfGetName = 107;
// 工作表函数, 获取名称定义
// object nameDefinition = XlCall.Excel(XlCall.xlfGetName, nameText, scopeRef);

public static readonly int xlfSetValue = 108;
// 工作表函数, 设置单元格值(通常用于宏)
// object setResult = XlCall.Excel(XlCall.xlfSetValue, reference, value);

public static readonly int xlfLog = 109;
// 工作表函数, 计算指定底数的对数
// object logValue = XlCall.Excel(XlCall.xlfLog, number, base);

public static readonly int xlfExec = 110;
// 工作表函数, 执行外部程序
// object execResult = XlCall.Excel(XlCall.xlfExec, program, windowState);

public static readonly int xlfChar = 111;
// 工作表函数, 返回代码对应的字符
// object character = XlCall.Excel(XlCall.xlfChar, number);

public static readonly int xlfLower = 112;
// 工作表函数, 将文本转换为小写
// object lowercaseText = XlCall.Excel(XlCall.xlfLower, text);

public static readonly int xlfUpper = 113;
// 工作表函数, 将文本转换为大写
// object uppercaseText = XlCall.Excel(XlCall.xlfUpper, text);

public static readonly int xlfProper = 114;
// 工作表函数, 将文本转换为首字母大写
// object properCaseText = XlCall.Excel(XlCall.xlfProper, text);

public static readonly int xlfLeft = 115;
// 工作表函数, 从文本左侧提取指定字符数
// object leftText = XlCall.Excel(XlCall.xlfLeft, text, numChars);

public static readonly int xlfRight = 116;
// 工作表函数, 从文本右侧提取指定字符数
// object rightText = XlCall.Excel(XlCall.xlfRight, text, numChars);

public static readonly int xlfExact = 117;
// 工作表函数, 比较两个文本是否完全相同(区分大小写)
// bool areExact = (bool)XlCall.Excel(XlCall.xlfExact, text1, text2);

public static readonly int xlfTrim = 118;
// 工作表函数, 移除文本中多余的空格
// object trimmedText = XlCall.Excel(XlCall.xlfTrim, text);

public static readonly int xlfReplace = 119;
// 工作表函数, 替换文本中的部分内容
// object replacedText = XlCall.Excel(XlCall.xlfReplace, oldText, startNum, numChars, newText);

public static readonly int xlfSubstitute = 120;
// 工作表函数, 替换文本中的特定文本
// object substitutedText = XlCall.Excel(XlCall.xlfSubstitute, text, oldText, newText, instanceNum);

public static readonly int xlfCode = 121;
// 工作表函数, 返回字符的数字代码
// object charCode = XlCall.Excel(XlCall.xlfCode, text);

public static readonly int xlfNames = 122;
// 工作表函数, 返回工作簿中的名称列表
// object namesArray = XlCall.Excel(XlCall.xlfNames, workbookRef, typeNum);

public static readonly int xlfDirectory = 123;
// 工作表函数, 返回当前目录路径
// object directoryPath = XlCall.Excel(XlCall.xlfDirectory);

public static readonly int xlfFind = 124;
// 工作表函数, 区分大小写查找文本位置
// object position = XlCall.Excel(XlCall.xlfFind, findText, withinText, startNum);

public static readonly int xlfCell = 125;
// 工作表函数, 返回单元格信息
// object cellInfo = XlCall.Excel(XlCall.xlfCell, infoType, reference);

public static readonly int xlfIserr = 126;
// 工作表函数, 判断是否为除#N/A外的错误值
// bool isErr = (bool)XlCall.Excel(XlCall.xlfIserr, value);

public static readonly int xlfIstext = 127;
// 工作表函数, 判断值是否为文本
// bool isText = (bool)XlCall.Excel(XlCall.xlfIstext, value);

public static readonly int xlfIsnumber = 128;
// 工作表函数, 判断值是否为数字
// bool isNumber = (bool)XlCall.Excel(XlCall.xlfIsnumber, value);

public static readonly int xlfIsblank = 129;
// 工作表函数, 判断引用是否为空单元格
// bool isBlank = (bool)XlCall.Excel(XlCall.xlfIsblank, reference);

public static readonly int xlfT = 130;
// 工作表函数, 将参数转换为文本
// object textValue = XlCall.Excel(XlCall.xlfT, value);

public static readonly int xlfN = 131;
// 工作表函数, 将参数转换为数值
// object numberValue = XlCall.Excel(XlCall.xlfN, value);

public static readonly int xlfFopen = 132;
// 工作表函数, 打开文件
// object fileHandle = XlCall.Excel(XlCall.xlfFopen, fileName, mode);

public static readonly int xlfFclose = 133;
// 工作表函数, 关闭文件
// object closeResult = XlCall.Excel(XlCall.xlfFclose, fileHandle);

public static readonly int xlfFsize = 134;
// 工作表函数, 返回文件大小
// object fileSize = XlCall.Excel(XlCall.xlfFsize, fileHandle);

public static readonly int xlfFreadln = 135;
// 工作表函数, 从文件中读取一行
// object fileLine = XlCall.Excel(XlCall.xlfFreadln, fileHandle, numBytes);

public static readonly int xlfFread = 136;
// 工作表函数, 从文件中读取指定字节数
// object fileData = XlCall.Excel(XlCall.xlfFread, fileHandle, numBytes);

public static readonly int xlfFwriteln = 137;
// 工作表函数, 向文件写入一行
// object writeResult = XlCall.Excel(XlCall.xlfFwriteln, fileHandle, text);

public static readonly int xlfFwrite = 138;
// 工作表函数, 向文件写入数据
// object writeResult = XlCall.Excel(XlCall.xlfFwrite, fileHandle, text);

public static readonly int xlfFpos = 139;
// 工作表函数, 返回或设置文件指针位置
// object filePosition = XlCall.Excel(XlCall.xlfFpos, fileHandle, position);

public static readonly int xlfDatevalue = 140;
// 工作表函数, 将文本日期转换为序列号
// object dateSerial = XlCall.Excel(XlCall.xlfDatevalue, dateText);

public static readonly int xlfTimevalue = 141;
// 工作表函数, 将文本时间转换为序列号
// object timeSerial = XlCall.Excel(XlCall.xlfTimevalue, timeText);

public static readonly int xlfSln = 142;
// 工作表函数, 直线法计算折旧
// object straightLineDep = XlCall.Excel(XlCall.xlfSln, cost, salvage, life);

public static readonly int xlfSyd = 143;
// 工作表函数, 年数总和法计算折旧
// object sumOfYearsDep = XlCall.Excel(XlCall.xlfSyd, cost, salvage, life, period);

public static readonly int xlfDdb = 144;
// 工作表函数, 双倍余额递减法计算折旧
// object doubleDecliningDep = XlCall.Excel(XlCall.xlfDdb, cost, salvage, life, period, factor);

public static readonly int xlfGetDef = 145;
// 工作表函数, 获取定义的名称或宏
// object definition = XlCall.Excel(XlCall.xlfGetDef, nameText, documentRef);

public static readonly int xlfReftext = 146;
// 工作表函数, 将引用转换为文本
// object refText = XlCall.Excel(XlCall.xlfReftext, reference, a1);

public static readonly int xlfTextref = 147;
// 工作表函数, 将文本转换为引用
// object reference = XlCall.Excel(XlCall.xlfTextref, refText, reference);

public static readonly int xlfIndirect = 148;
// 工作表函数, 返回由文本字符串指定的引用
// object indirectRef = XlCall.Excel(XlCall.xlfIndirect, refText, a1);

public static readonly int xlfRegister = 149;
// 工作表函数, 注册DLL函数或代码资源
// object registerResult = XlCall.Excel(XlCall.xlfRegister, moduleText, procedure, typeText, functionText, argumentText1, ...);

public static readonly int xlfCall = 150;
// 工作表函数, 调用注册的DLL函数或代码
// object callResult = XlCall.Excel(XlCall.xlfCall, registerId, arg1, ...);

public static readonly int xlfAddBar = 151;
// 工作表函数, 添加自定义菜单栏
// object menuBarId = XlCall.Excel(XlCall.xlfAddBar, barName, menuRef);

public static readonly int xlfAddMenu = 152;
// 工作表函数, 添加菜单项
// object menuResult = XlCall.Excel(XlCall.xlfAddMenu, menuText, commandArray, position, menuRef);

public static readonly int xlfAddCommand = 153;
// 工作表函数, 添加命令到菜单
// object commandResult = XlCall.Excel(XlCall.xlfAddCommand, menuRef, commandText, macroRef, position);

public static readonly int xlfEnableCommand = 154;
// 工作表函数, 启用或禁用菜单命令
// object enableResult = XlCall.Excel(XlCall.xlfEnableCommand, menuRef, commandRef, enable);

public static readonly int xlfCheckCommand = 155;
// 工作表函数, 设置菜单命令的复选标记
// object checkResult = XlCall.Excel(XlCall.xlfCheckCommand, menuRef, commandRef, check);

public static readonly int xlfRenameCommand = 156;
// 工作表函数, 重命名菜单命令
// object renameResult = XlCall.Excel(XlCall.xlfRenameCommand, menuRef, commandRef, newName);

public static readonly int xlfShowBar = 157;
// 工作表函数, 显示菜单栏
// object showResult = XlCall.Excel(XlCall.xlfShowBar, barRef);

public static readonly int xlfDeleteMenu = 158;
// 工作表函数, 删除菜单项
// object deleteResult = XlCall.Excel(XlCall.xlfDeleteMenu, menuRef, commandRef);

public static readonly int xlfDeleteCommand = 159;
// 工作表函数, 删除菜单命令
// object deleteResult = XlCall.Excel(XlCall.xlfDeleteCommand, menuRef, commandRef);

public static readonly int xlfGetChartItem = 160;
// 工作表函数, 获取图表项信息
// object chartItemInfo = XlCall.Excel(XlCall.xlfGetChartItem, x, y, itemID);

public static readonly int xlfDialogBox = 161;
// 工作表函数, 显示自定义对话框
// object dialogResult = XlCall.Excel(XlCall.xlfDialogBox, dialogRef);

public static readonly int xlfClean = 162;
// 工作表函数, 删除文本中所有非打印字符
// object cleanedText = XlCall.Excel(XlCall.xlfClean, text);

public static readonly int xlfMdeterm = 163;
// 工作表函数, 返回数组的矩阵行列式
// object determinant = XlCall.Excel(XlCall.xlfMdeterm, array);

public static readonly int xlfMinverse = 164;
// 工作表函数, 返回数组的逆矩阵
// object inverseMatrix = XlCall.Excel(XlCall.xlfMinverse, array);

public static readonly int xlfMmult = 165;
// 工作表函数, 返回两个数组的矩阵乘积
// object matrixProduct = XlCall.Excel(XlCall.xlfMmult, array1, array2);

public static readonly int xlfFiles = 166;
// 工作表函数, 返回目录中的文件列表
// object filesArray = XlCall.Excel(XlCall.xlfFiles, directoryMask);

public static readonly int xlfIpmt = 167;
// 工作表函数, 计算投资的利息支付
// object interestPayment = XlCall.Excel(XlCall.xlfIpmt, rate, per, nper, pv, fv, type);

public static readonly int xlfPpmt = 168;
// 工作表函数, 计算投资的本金支付
// object principalPayment = XlCall.Excel(XlCall.xlfPpmt, rate, per, nper, pv, fv, type);

public static readonly int xlfCounta = 169;
// 工作表函数, 计算非空单元格数量
// object count = XlCall.Excel(XlCall.xlfCounta, rangeRef);

public static readonly int xlfCancelKey = 170;
// 工作表函数, 设置取消键处理
// object cancelHandler = XlCall.Excel(XlCall.xlfCancelKey, macroRef, keyRef);

public static readonly int xlfInitiate = 175;
// 工作表函数, 初始化DDE通道
// object channelId = XlCall.Excel(XlCall.xlfInitiate, application, topic);

public static readonly int xlfRequest = 176;
// 工作表函数, 通过DDE请求数据
// object ddeData = XlCall.Excel(XlCall.xlfRequest, channelId, item);

public static readonly int xlfPoke = 177;
// 工作表函数, 通过DDE发送数据
// object pokeResult = XlCall.Excel(XlCall.xlfPoke, channelId, item, data);

public static readonly int xlfExecute = 178;
// 工作表函数, 通过DDE执行命令
// object executeResult = XlCall.Excel(XlCall.xlfExecute, channelId, command);

public static readonly int xlfTerminate = 179;
// 工作表函数, 关闭DDE通道
// object terminateResult = XlCall.Excel(XlCall.xlfTerminate, channelId);

public static readonly int xlfRestart = 180;
// 工作表函数, 重启Excel
// object restartResult = XlCall.Excel(XlCall.xlfRestart, saveFiles);

public static readonly int xlfHelp = 181;
// 工作表函数, 显示帮助
// object helpResult = XlCall.Excel(XlCall.xlfHelp, helpFile, helpContextID);

public static readonly int xlfGetBar = 182;
// 工作表函数, 获取菜单栏信息
// object barInfo = XlCall.Excel(XlCall.xlfGetBar, barNum, menu, command);

public static readonly int xlfProduct = 183;
// 工作表函数, 计算参数的乘积
// object product = XlCall.Excel(XlCall.xlfProduct, number1, number2, ...);

public static readonly int xlfFact = 184;
// 工作表函数, 计算数的阶乘
// object factorial = XlCall.Excel(XlCall.xlfFact, number);

public static readonly int xlfGetCell = 185;
// 工作表函数, 获取单元格信息(旧版本)
// object cellInfo = XlCall.Excel(XlCall.xlfGetCell, infoType, reference);

public static readonly int xlfGetWorkspace = 186;
// 工作表函数, 获取工作环境信息
// object workspaceInfo = XlCall.Excel(XlCall.xlfGetWorkspace, infoNum);

public static readonly int xlfGetWindow = 187;
// 工作表函数, 获取窗口信息
// object windowInfo = XlCall.Excel(XlCall.xlfGetWindow, infoNum, windowText);

public static readonly int xlfGetDocument = 188;
// 工作表函数, 获取文档信息
// object documentInfo = XlCall.Excel(XlCall.xlfGetDocument, infoNum, nameText);
public static readonly int xlfDproduct = 189;
// 工作表函数, 对数据库中满足条件的数值求积
// object product = XlCall.Excel(XlCall.xlfDproduct, database, field, criteria);

public static readonly int xlfIsnontext = 190;
// 工作表函数, 判断值是否为非文本
// bool isNonText = (bool)XlCall.Excel(XlCall.xlfIsnontext, value);

public static readonly int xlfGetNote = 191;
// 工作表函数, 获取单元格批注
// object noteText = XlCall.Excel(XlCall.xlfGetNote, reference, startChar, numChars);

public static readonly int xlfNote = 192;
// 工作表函数, 添加或修改单元格批注
// object noteResult = XlCall.Excel(XlCall.xlfNote, reference, text, startChar, numChars);

public static readonly int xlfStdevp = 193;
// 工作表函数, 计算总体标准差
// object stdevp = XlCall.Excel(XlCall.xlfStdevp, rangeRef);

public static readonly int xlfVarp = 194;
// 工作表函数, 计算总体方差
// object varp = XlCall.Excel(XlCall.xlfVarp, rangeRef);

public static readonly int xlfDstdevp = 195;
// 工作表函数, 计算数据库中满足条件的总体标准差
// object dstdevp = XlCall.Excel(XlCall.xlfDstdevp, database, field, criteria);

public static readonly int xlfDvarp = 196;
// 工作表函数, 计算数据库中满足条件的总体方差
// object dvarp = XlCall.Excel(XlCall.xlfDvarp, database, field, criteria);

public static readonly int xlfTrunc = 197;
// 工作表函数, 将数字截尾取整
// object truncated = XlCall.Excel(XlCall.xlfTrunc, number, numDigits);

public static readonly int xlfIslogical = 198;
// 工作表函数, 判断值是否为逻辑值
// bool isLogical = (bool)XlCall.Excel(XlCall.xlfIslogical, value);

public static readonly int xlfDcounta = 199;
// 工作表函数, 统计数据库中满足条件的非空单元格数量
// object count = XlCall.Excel(XlCall.xlfDcounta, database, field, criteria);

public static readonly int xlfDeleteBar = 200;
// 工作表函数, 删除自定义菜单栏
// object deleteResult = XlCall.Excel(XlCall.xlfDeleteBar, barRef);

public static readonly int xlfUnregister = 201;
// 工作表函数, 取消注册DLL函数
// object unregisterResult = XlCall.Excel(XlCall.xlfUnregister, registerId);

public static readonly int xlfUsdollar = 204;
// 工作表函数, 使用美元货币格式转换数字
// object dollarText = XlCall.Excel(XlCall.xlfUsdollar, number, decimals);

public static readonly int xlfFindb = 205;
// 工作表函数, 区分大小写查找双字节文本位置
// object position = XlCall.Excel(XlCall.xlfFindb, findText, withinText, startNum);

public static readonly int xlfSearchb = 206;
// 工作表函数, 不区分大小写查找双字节文本位置
// object position = XlCall.Excel(XlCall.xlfSearchb, findText, withinText, startNum);

public static readonly int xlfReplaceb = 207;
// 工作表函数, 替换双字节文本中的部分内容
// object replacedText = XlCall.Excel(XlCall.xlfReplaceb, oldText, startNum, numBytes, newText);

public static readonly int xlfLeftb = 208;
// 工作表函数, 从双字节文本左侧提取指定字节数
// object leftText = XlCall.Excel(XlCall.xlfLeftb, text, numBytes);

public static readonly int xlfRightb = 209;
// 工作表函数, 从双字节文本右侧提取指定字节数
// object rightText = XlCall.Excel(XlCall.xlfRightb, text, numBytes);

public static readonly int xlfMidb = 210;
// 工作表函数, 从双字节文本中提取指定位置和长度的子字符串
// object substring = XlCall.Excel(XlCall.xlfMidb, text, startNum, numBytes);
public static readonly int xlfLenb = 211;
// 工作表函数, 返回双字节文本的字节数
// object byteLength = XlCall.Excel(XlCall.xlfLenb, text);

public static readonly int xlfRoundup = 212;
// 工作表函数, 向上舍入数字
// object roundedUp = XlCall.Excel(XlCall.xlfRoundup, number, numDigits);

public static readonly int xlfRounddown = 213;
// 工作表函数, 向下舍入数字
// object roundedDown = XlCall.Excel(XlCall.xlfRounddown, number, numDigits);

public static readonly int xlfAsc = 214;
// 工作表函数, 将双字节字符转换为单字节字符
// object asciiText = XlCall.Excel(XlCall.xlfAsc, text);

public static readonly int xlfDbcs = 215;
// 工作表函数, 将单字节字符转换为双字节字符
// object dbcsText = XlCall.Excel(XlCall.xlfDbcs, text);

public static readonly int xlfRank = 216;
// 工作表函数, 返回数字在列表中的排位
// object rank = XlCall.Excel(XlCall.xlfRank, number, ref, order);

public static readonly int xlfAddress = 219;
// 工作表函数, 创建引用文本
// object addressText = XlCall.Excel(XlCall.xlfAddress, rowNum, colNum, absNum, a1, sheetText);

public static readonly int xlfDays360 = 220;
// 工作表函数, 按每年360天计算两个日期之间的天数
// object days = XlCall.Excel(XlCall.xlfDays360, startDate, endDate, method);

public static readonly int xlfToday = 221;
// 工作表函数, 返回当前日期
// object currentDate = XlCall.Excel(XlCall.xlfToday);

public static readonly int xlfVdb = 222;
// 工作表函数, 可变余额递减法计算折旧
// object variableDep = XlCall.Excel(XlCall.xlfVdb, cost, salvage, life, startPeriod, endPeriod, factor, noSwitch);

public static readonly int xlfMedian = 227;
// 工作表函数, 计算中位数
// object median = XlCall.Excel(XlCall.xlfMedian, rangeRef);

public static readonly int xlfSumproduct = 228;
// 工作表函数, 计算数组对应元素的乘积之和
// object sumProduct = XlCall.Excel(XlCall.xlfSumproduct, array1, array2, ...);

public static readonly int xlfSinh = 229;
// 工作表函数, 计算双曲正弦值
// object sinhValue = XlCall.Excel(XlCall.xlfSinh, number);

public static readonly int xlfCosh = 230;
// 工作表函数, 计算双曲余弦值
// object coshValue = XlCall.Excel(XlCall.xlfCosh, number);

public static readonly int xlfTanh = 231;
// 工作表函数, 计算双曲正切值
// object tanhValue = XlCall.Excel(XlCall.xlfTanh, number);

public static readonly int xlfAsinh = 232;
// 工作表函数, 计算反双曲正弦值
// object asinhValue = XlCall.Excel(XlCall.xlfAsinh, number);

public static readonly int xlfAcosh = 233;
// 工作表函数, 计算反双曲余弦值
// object acoshValue = XlCall.Excel(XlCall.xlfAcosh, number);

public static readonly int xlfAtanh = 234;
// 工作表函数, 计算反双曲正切值
// object atanhValue = XlCall.Excel(XlCall.xlfAtanh, number);

public static readonly int xlfDget = 235;
// 工作表函数, 从数据库中提取满足条件的单个值
// object extractedValue = XlCall.Excel(XlCall.xlfDget, database, field, criteria);

public static readonly int xlfCreateObject = 236;
// 工作表函数, 创建OLE对象
// object oleObject = XlCall.Excel(XlCall.xlfCreateObject, progID);

public static readonly int xlfVolatile = 237;
// 工作表函数, 将函数标记为易失性函数(每次计算都重新计算)
// object volatileResult = XlCall.Excel(XlCall.xlfVolatile, volatileFlag);

public static readonly int xlfLastError = 238;
// 工作表函数, 返回上次错误信息
// object lastError = XlCall.Excel(XlCall.xlfLastError);

public static readonly int xlfCustomUndo = 239;
// 工作表函数, 自定义撤销操作
// object customUndoResult = XlCall.Excel(XlCall.xlfCustomUndo, undoText, repeatText);

public static readonly int xlfCustomRepeat = 240;
// 工作表函数, 自定义重复操作
// object customRepeatResult = XlCall.Excel(XlCall.xlfCustomRepeat, repeatText);

public static readonly int xlfFormulaConvert = 241;
// 工作表函数, 转换公式引用样式
// object convertedFormula = XlCall.Excel(XlCall.xlfFormulaConvert, formulaText, fromA1, toA1, absRel, externalRef);

public static readonly int xlfGetLinkInfo = 242;
// 工作表函数, 获取链接信息
// object linkInfo = XlCall.Excel(XlCall.xlfGetLinkInfo, linkText, typeOfInfo, kindOfInfo);

public static readonly int xlfTextBox = 243;
// 工作表函数, 文本框相关操作
// object textBoxResult = XlCall.Excel(XlCall.xlfTextBox, text, left, top, width, height, type);

public static readonly int xlfInfo = 244;
// 工作表函数, 返回当前操作环境信息
// object infoValue = XlCall.Excel(XlCall.xlfInfo, typeText);

public static readonly int xlfGroup = 245;
// 工作表函数, 分组对象
// object groupResult = XlCall.Excel(XlCall.xlfGroup, objects);

public static readonly int xlfGetObject = 246;
// 工作表函数, 获取OLE对象
// object oleObject = XlCall.Excel(XlCall.xlfGetObject, fileName, progID);

public static readonly int xlfDb = 247;
// 工作表函数, 余额递减法计算折旧
// object dbDepreciation = XlCall.Excel(XlCall.xlfDb, cost, salvage, life, period, month);

public static readonly int xlfPause = 248;
// 工作表函数, 暂停宏执行
// object pauseResult = XlCall.Excel(XlCall.xlfPause, pauseTime);

public static readonly int xlfResume = 251;
// 工作表函数, 恢复挂起的宏
// object resumeResult = XlCall.Excel(XlCall.xlfResume, macroRef);

public static readonly int xlfFrequency = 252;
// 工作表函数, 计算频率分布
// object frequencyArray = XlCall.Excel(XlCall.xlfFrequency, dataArray, binsArray);

public static readonly int xlfAddToolbar = 253;
// 工作表函数, 添加自定义工具栏
// object toolbarId = XlCall.Excel(XlCall.xlfAddToolbar, barId, position);

public static readonly int xlfDeleteToolbar = 254;
// 工作表函数, 删除自定义工具栏
// object deleteResult = XlCall.Excel(XlCall.xlfDeleteToolbar, barId);

public static readonly int xlfResetToolbar = 256;
// 工作表函数, 重置工具栏到默认状态
// object resetResult = XlCall.Excel(XlCall.xlfResetToolbar, barId);

public static readonly int xlfEvaluate = 257;
// 工作表函数, 计算文本表达式
// object evaluatedValue = XlCall.Excel(XlCall.xlfEvaluate, formulaText);

public static readonly int xlfGetToolbar = 258;
// 工作表函数, 获取工具栏信息
// object toolbarInfo = XlCall.Excel(XlCall.xlfGetToolbar, barId, position, menu, command);

public static readonly int xlfGetTool = 259;
// 工作表函数, 获取工具栏按钮信息
// object toolInfo = XlCall.Excel(XlCall.xlfGetTool, barId, position);

public static readonly int xlfSpellingCheck = 260;
// 工作表函数, 检查拼写
// object spellingResult = XlCall.Excel(XlCall.xlfSpellingCheck, wordText, customDict, ignoreUppercase);

public static readonly int xlfErrorType = 261;
// 工作表函数, 返回错误值的类型
// object errorType = XlCall.Excel(XlCall.xlfErrorType, errorVal);

public static readonly int xlfAppTitle = 262;
// 工作表函数, 设置或返回应用程序标题
// object appTitle = XlCall.Excel(XlCall.xlfAppTitle, titleText, updateScreen);

public static readonly int xlfWindowTitle = 263;
// 工作表函数, 设置或返回窗口标题
// object windowTitle = XlCall.Excel(XlCall.xlfWindowTitle, titleText, windowText);

public static readonly int xlfSaveToolbar = 264;
// 工作表函数, 保存工具栏设置
// object saveResult = XlCall.Excel(XlCall.xlfSaveToolbar, barId, fileName);

public static readonly int xlfEnableTool = 265;
// 工作表函数, 启用或禁用工具栏按钮
// object enableResult = XlCall.Excel(XlCall.xlfEnableTool, barId, position, enable);

public static readonly int xlfPressTool = 266;
// 工作表函数, 模拟按下工具栏按钮
// object pressResult = XlCall.Excel(XlCall.xlfPressTool, barId, position, down);

public static readonly int xlfRegisterId = 267;
// 工作表函数, 返回已注册函数的ID
// object registerId = XlCall.Excel(XlCall.xlfRegisterId, moduleText, procedure);

public static readonly int xlfGetWorkbook = 268;
// 工作表函数, 获取工作簿信息
// object workbookInfo = XlCall.Excel(XlCall.xlfGetWorkbook, infoNum, nameText);

public static readonly int xlfAvedev = 269;
// 工作表函数, 计算平均绝对偏差
// object averageDeviation = XlCall.Excel(XlCall.xlfAvedev, rangeRef);

public static readonly int xlfBetadist = 270;
// 工作表函数, 计算Beta分布
// object betaDist = XlCall.Excel(XlCall.xlfBetadist, x, alpha, beta, a, b);

public static readonly int xlfGammaln = 271;
// 工作表函数, 计算伽马函数的自然对数
// object gammaLn = XlCall.Excel(XlCall.xlfGammaln, x);

public static readonly int xlfBetainv = 272;
// 工作表函数, 计算Beta分布的逆函数
// object betaInv = XlCall.Excel(XlCall.xlfBetainv, probability, alpha, beta, a, b);

public static readonly int xlfBinomdist = 273;
// 工作表函数, 计算二项分布
// object binomDist = XlCall.Excel(XlCall.xlfBinomdist, numberS, trials, probabilityS, cumulative);

public static readonly int xlfChidist = 274;
// 工作表函数, 计算卡方分布
// object chiDist = XlCall.Excel(XlCall.xlfChidist, x, degreesFreedom);

public static readonly int xlfChiinv = 275;
// 工作表函数, 计算卡方分布的逆函数
// object chiInv = XlCall.Excel(XlCall.xlfChiinv, probability, degreesFreedom);

public static readonly int xlfCombin = 276;
// 工作表函数, 计算组合数
// object combinations = XlCall.Excel(XlCall.xlfCombin, number, numberChosen);

public static readonly int xlfConfidence = 277;
// 工作表函数, 计算置信区间
// object confidence = XlCall.Excel(XlCall.xlfConfidence, alpha, standardDev, size);

public static readonly int xlfCritbinom = 278;
// 工作表函数, 计算二项分布的临界值
// object critBinom = XlCall.Excel(XlCall.xlfCritbinom, trials, probabilityS, alpha);

public static readonly int xlfEven = 279;
// 工作表函数, 向上舍入到最接近的偶数
// object evenNumber = XlCall.Excel(XlCall.xlfEven, number);

public static readonly int xlfExpondist = 280;
// 工作表函数, 计算指数分布
// object expDist = XlCall.Excel(XlCall.xlfExpondist, x, lambda, cumulative);
public static readonly int xlfFdist = 281;
// 工作表函数, 计算F分布
// object fDist = XlCall.Excel(XlCall.xlfFdist, x, degreesFreedom1, degreesFreedom2);

public static readonly int xlfFinv = 282;
// 工作表函数, 计算F分布的逆函数
// object fInv = XlCall.Excel(XlCall.xlfFinv, probability, degreesFreedom1, degreesFreedom2);

public static readonly int xlfFisher = 283;
// 工作表函数, 计算Fisher变换
// object fisherTransform = XlCall.Excel(XlCall.xlfFisher, x);

public static readonly int xlfFisherinv = 284;
// 工作表函数, 计算Fisher逆变换
// object fisherInv = XlCall.Excel(XlCall.xlfFisherinv, y);

public static readonly int xlfFloor = 285;
// 工作表函数, 向下舍入到最接近的指定基数的倍数
// object floorValue = XlCall.Excel(XlCall.xlfFloor, number, significance);

public static readonly int xlfGammadist = 286;
// 工作表函数, 计算伽马分布
// object gammaDist = XlCall.Excel(XlCall.xlfGammadist, x, alpha, beta, cumulative);

public static readonly int xlfGammainv = 287;
// 工作表函数, 计算伽马分布的逆函数
// object gammaInv = XlCall.Excel(XlCall.xlfGammainv, probability, alpha, beta);

public static readonly int xlfCeiling = 288;
// 工作表函数, 向上舍入到最接近的指定基数的倍数
// object ceilingValue = XlCall.Excel(XlCall.xlfCeiling, number, significance);

public static readonly int xlfHypgeomdist = 289;
// 工作表函数, 计算超几何分布
// object hypergeomDist = XlCall.Excel(XlCall.xlfHypgeomdist, sampleS, numberSample, populationS, numberPopulation);

public static readonly int xlfLognormdist = 290;
// 工作表函数, 计算对数正态分布
// object lognormDist = XlCall.Excel(XlCall.xlfLognormdist, x, mean, standardDev);

public static readonly int xlfLoginv = 291;
// 工作表函数, 计算对数正态分布的逆函数
// object lognormInv = XlCall.Excel(XlCall.xlfLoginv, probability, mean, standardDev);

public static readonly int xlfNegbinomdist = 292;
// 工作表函数, 计算负二项分布
// object negBinomDist = XlCall.Excel(XlCall.xlfNegbinomdist, numberF, numberS, probabilityS);

public static readonly int xlfNormdist = 293;
// 工作表函数, 计算正态分布
// object normDist = XlCall.Excel(XlCall.xlfNormdist, x, mean, standardDev, cumulative);

public static readonly int xlfNormsdist = 294;
// 工作表函数, 计算标准正态分布
// object normSDist = XlCall.Excel(XlCall.xlfNormsdist, z);

public static readonly int xlfNorminv = 295;
// 工作表函数, 计算正态分布的逆函数
// object normInv = XlCall.Excel(XlCall.xlfNorminv, probability, mean, standardDev);

public static readonly int xlfNormsinv = 296;
// 工作表函数, 计算标准正态分布的逆函数
// object normSInv = XlCall.Excel(XlCall.xlfNormsinv, probability);

public static readonly int xlfStandardize = 297;
// 工作表函数, 计算标准化值
// object standardized = XlCall.Excel(XlCall.xlfStandardize, x, mean, standardDev);

public static readonly int xlfOdd = 298;
// 工作表函数, 向上舍入到最接近的奇数
// object oddNumber = XlCall.Excel(XlCall.xlfOdd, number);

public static readonly int xlfPermut = 299;
// 工作表函数, 计算排列数
// object permutations = XlCall.Excel(XlCall.xlfPermut, number, numberChosen);

public static readonly int xlfPoisson = 300;
// 工作表函数, 计算泊松分布
// object poissonDist = XlCall.Excel(XlCall.xlfPoisson, x, mean, cumulative);

public static readonly int xlfTdist = 301;
// 工作表函数, 计算t分布
// object tDist = XlCall.Excel(XlCall.xlfTdist, x, degreesFreedom, tails);    

public static readonly int xlfWeibull = 302;
// 工作表函数, 计算威布尔分布
// object weibullDist = XlCall.Excel(XlCall.xlfWeibull, x, alpha, beta, cumulative);

public static readonly int xlfSumxmy2 = 303;
// 工作表函数, 计算两数组对应数值之差的平方和
// object sumDiffSquared = XlCall.Excel(XlCall.xlfSumxmy2, arrayX, arrayY);

public static readonly int xlfSumx2my2 = 304;
// 工作表函数, 计算两数组对应数值的平方差之和
// object sumSqDiff = XlCall.Excel(XlCall.xlfSumx2my2, arrayX, arrayY);

public static readonly int xlfSumx2py2 = 305;
// 工作表函数, 计算两数组对应数值的平方和之和
// object sumSqSum = XlCall.Excel(XlCall.xlfSumx2py2, arrayX, arrayY);

public static readonly int xlfChitest = 306;
// 工作表函数, 计算独立性检验的卡方检验值
// object chiTest = XlCall.Excel(XlCall.xlfChitest, actualRange, expectedRange);

public static readonly int xlfCorrel = 307;
// 工作表函数, 计算两个数据集的相关系数
// object correlation = XlCall.Excel(XlCall.xlfCorrel, array1, array2);

public static readonly int xlfCovar = 308;
// 工作表函数, 计算协方差
// object covariance = XlCall.Excel(XlCall.xlfCovar, array1, array2);

public static readonly int xlfForecast = 309;
// 工作表函数, 根据线性趋势预测值
// object forecastValue = XlCall.Excel(XlCall.xlfForecast, x, knownYs, knownXs);

public static readonly int xlfFtest = 310;
// 工作表函数, 计算F检验结果
// object fTest = XlCall.Excel(XlCall.xlfFtest, array1, array2);

public static readonly int xlfIntercept = 311;
// 工作表函数, 计算线性回归的截距
// object intercept = XlCall.Excel(XlCall.xlfIntercept, knownYs, knownXs);

public static readonly int xlfPearson = 312;
// 工作表函数, 计算皮尔逊相关系数
// object pearsonCorr = XlCall.Excel(XlCall.xlfPearson, array1, array2);

public static readonly int xlfRsq = 313;
// 工作表函数, 计算判定系数R平方
// object rSquared = XlCall.Excel(XlCall.xlfRsq, knownYs, knownXs);

public static readonly int xlfSteyx = 314;
// 工作表函数, 计算回归的标准误差
// object standardError = XlCall.Excel(XlCall.xlfSteyx, knownYs, knownXs);

public static readonly int xlfSlope = 315;
// 工作表函数, 计算线性回归的斜率
// object slope = XlCall.Excel(XlCall.xlfSlope, knownYs, knownXs);

public static readonly int xlfTtest = 316;
// 工作表函数, 计算t检验结果
// object tTest = XlCall.Excel(XlCall.xlfTtest, array1, array2, tails, type);

public static readonly int xlfProb = 317;
// 工作表函数, 计算事件落在指定区间的概率
// object probability = XlCall.Excel(XlCall.xlfProb, xRange, probRange, lowerLimit, upperLimit);

public static readonly int xlfDevsq = 318;
// 工作表函数, 计算偏差平方和
// object deviationSqSum = XlCall.Excel(XlCall.xlfDevsq, rangeRef);

public static readonly int xlfGeomean = 319;
// 工作表函数, 计算几何平均值
// object geometricMean = XlCall.Excel(XlCall.xlfGeomean, rangeRef);

public static readonly int xlfHarmean = 320;
// 工作表函数, 计算调和平均值
// object harmonicMean = XlCall.Excel(XlCall.xlfHarmean, rangeRef);

public static readonly int xlfSumsq = 321;
// 工作表函数, 计算参数的平方和
// object sumSquares = XlCall.Excel(XlCall.xlfSumsq, number1, number2, ...);

public static readonly int xlfKurt = 322;
// 工作表函数, 计算峰度
// object kurtosis = XlCall.Excel(XlCall.xlfKurt, rangeRef);

public static readonly int xlfSkew = 323;
// 工作表函数, 计算偏度
// object skewness = XlCall.Excel(XlCall.xlfSkew, rangeRef);

public static readonly int xlfZtest = 324;
// 工作表函数, 计算Z检验的单尾概率值
// object zTest = XlCall.Excel(XlCall.xlfZtest, array, x, sigma);

public static readonly int xlfLarge = 325;
// 工作表函数, 返回数据集中第k个最大值
// object kthLargest = XlCall.Excel(XlCall.xlfLarge, array, k);

public static readonly int xlfSmall = 326;
// 工作表函数, 返回数据集中第k个最小值
// object kthSmallest = XlCall.Excel(XlCall.xlfSmall, array, k);

public static readonly int xlfQuartile = 327;
// 工作表函数, 返回数据集的四分位数
// object quartile = XlCall.Excel(XlCall.xlfQuartile, array, quart);

public static readonly int xlfPercentile = 328;
// 工作表函数, 返回数据集的第k个百分点的值
// object percentile = XlCall.Excel(XlCall.xlfPercentile, array, k);

public static readonly int xlfPercentrank = 329;
// 工作表函数, 返回数据集中值的百分比排位
// object percentRank = XlCall.Excel(XlCall.xlfPercentrank, array, x, significance);

public static readonly int xlfMode = 330;
// 工作表函数, 返回数据集中出现频率最高的值
// object modeValue = XlCall.Excel(XlCall.xlfMode, rangeRef);

public static readonly int xlfTrimmean = 331;
// 工作表函数, 计算数据集的内部平均值
// object trimmedMean = XlCall.Excel(XlCall.xlfTrimmean, array, percent);

public static readonly int xlfTinv = 332;
// 工作表函数, 计算t分布的逆函数
// object tInv = XlCall.Excel(XlCall.xlfTinv, probability, degreesFreedom);

public static readonly int xlfMovieCommand = 334;
// 工作表函数, 控制视频播放
// object movieCmdResult = XlCall.Excel(XlCall.xlfMovieCommand, command, argument);

public static readonly int xlfGetMovie = 335;
// 工作表函数, 获取视频对象
// object movieObject = XlCall.Excel(XlCall.xlfGetMovie, indexNum);

public static readonly int xlfConcatenate = 336;
// 工作表函数, 连接多个文本字符串
// object concatenatedText = XlCall.Excel(XlCall.xlfConcatenate, text1, text2, ...);

public static readonly int xlfPower = 337;
// 工作表函数, 计算数的乘幂
// object powerResult = XlCall.Excel(XlCall.xlfPower, number, power);

public static readonly int xlfPivotAddData = 338;
// 工作表函数, 向数据透视表添加数据
// object pivotAddResult = XlCall.Excel(XlCall.xlfPivotAddData, pivotTable, dataField, data);

public static readonly int xlfGetPivotTable = 339;
// 工作表函数, 获取数据透视表信息
// object pivotTableInfo = XlCall.Excel(XlCall.xlfGetPivotTable, pivotTable);

public static readonly int xlfGetPivotField = 340;
// 工作表函数, 获取数据透视表字段信息
// object pivotFieldInfo = XlCall.Excel(XlCall.xlfGetPivotField, pivotTable, field);

public static readonly int xlfGetPivotItem = 341;
// 工作表函数, 获取数据透视表项信息
// object pivotItemInfo = XlCall.Excel(XlCall.xlfGetPivotItem, pivotTable, field, item);

public static readonly int xlfRadians = 342;
// 工作表函数, 将角度转换为弧度
// object radiansValue = XlCall.Excel(XlCall.xlfRadians, angle);

public static readonly int xlfDegrees = 343;
// 工作表函数, 将弧度转换为角度
// object degreesValue = XlCall.Excel(XlCall.xlfDegrees, angle);

public static readonly int xlfSubtotal = 344;
// 工作表函数, 对列表或数据库进行分类汇总
// object subtotalValue = XlCall.Excel(XlCall.xlfSubtotal, functionNum, ref1, ref2, ...);
public static readonly int xlfSumif = 345;
// 工作表函数, 对满足条件的单元格求和
// object sumIf = XlCall.Excel(XlCall.xlfSumif, range, criteria, sumRange);

public static readonly int xlfCountif = 346;
// 工作表函数, 统计满足条件的单元格数量
// object countIf = XlCall.Excel(XlCall.xlfCountif, range, criteria);

public static readonly int xlfCountblank = 347;
// 工作表函数, 统计空白单元格数量
// object countBlank = XlCall.Excel(XlCall.xlfCountblank, rangeRef);

public static readonly int xlfScenarioGet = 348;
// 工作表函数, 获取方案信息
// object scenarioInfo = XlCall.Excel(XlCall.xlfScenarioGet, scenarioName, resultType);

public static readonly int xlfOptionsListsGet = 349;
// 工作表函数, 获取选项列表
// object optionsList = XlCall.Excel(XlCall.xlfOptionsListsGet, listType);

public static readonly int xlfIspmt = 350;
// 工作表函数, 计算特定投资期内的利息支付
// object interestPayment = XlCall.Excel(XlCall.xlfIspmt, rate, per, nper, pv);

public static readonly int xlfDatedif = 351;
// 工作表函数, 计算两个日期之间的天数、月数或年数
// object dateDiff = XlCall.Excel(XlCall.xlfDatedif, startDate, endDate, unit);

public static readonly int xlfDatestring = 352;
// 工作表函数, 将序列号转换为日期文本
// object dateString = XlCall.Excel(XlCall.xlfDatestring, dateSerial);

public static readonly int xlfNumberstring = 353;
// 工作表函数, 将数字转换为中文文本
// object numberString = XlCall.Excel(XlCall.xlfNumberstring, number, type);

public static readonly int xlfRoman = 354;
// 工作表函数, 将阿拉伯数字转换为罗马数字文本
// object romanNumeral = XlCall.Excel(XlCall.xlfRoman, number, form);

public static readonly int xlfOpenDialog = 355;
// 工作表函数, 显示打开文件对话框
// object openDialogResult = XlCall.Excel(XlCall.xlfOpenDialog, fileFilter, filterIndex, title, buttonText);

public static readonly int xlfSaveDialog = 356;
// 工作表函数, 显示保存文件对话框
// object saveDialogResult = XlCall.Excel(XlCall.xlfSaveDialog, fileFilter, filterIndex, title, buttonText);

public static readonly int xlfViewGet = 357;
// 工作表函数, 获取视图信息
// object viewInfo = XlCall.Excel(XlCall.xlfViewGet, viewName, infoType);

public static readonly int xlfGetpivotdata = 358;
// 工作表函数, 从数据透视表检索数据
// object pivotData = XlCall.Excel(XlCall.xlfGetpivotdata, pivotTable, dataField, field1, item1, ...);

public static readonly int xlfHyperlink = 359;
// 工作表函数, 创建超链接
// object hyperlink = XlCall.Excel(XlCall.xlfHyperlink, linkLocation, friendlyName);

public static readonly int xlfPhonetic = 360;
// 工作表函数, 提取文本中的拼音字符
// object phoneticText = XlCall.Excel(XlCall.xlfPhonetic, reference);

public static readonly int xlfAveragea = 361;
// 工作表函数, 计算参数的平均值(包括逻辑值和文本)
// object averageA = XlCall.Excel(XlCall.xlfAveragea, rangeRef);

public static readonly int xlfMaxa = 362;
// 工作表函数, 返回参数的最大值(包括逻辑值和文本)
// object maxA = XlCall.Excel(XlCall.xlfMaxa, rangeRef);

public static readonly int xlfMina = 363;
// 工作表函数, 返回参数的最小值(包括逻辑值和文本)
// object minA = XlCall.Excel(XlCall.xlfMina, rangeRef);

public static readonly int xlfStdevpa = 364;
// 工作表函数, 计算总体标准差(包括逻辑值和文本)
// object stdevpA = XlCall.Excel(XlCall.xlfStdevpa, rangeRef);

public static readonly int xlfVarpa = 365;
// 工作表函数, 计算总体方差(包括逻辑值和文本)
// object varpA = XlCall.Excel(XlCall.xlfVarpa, rangeRef);

public static readonly int xlfStdeva = 366;
// 工作表函数, 计算样本标准差(包括逻辑值和文本)
// object stdevA = XlCall.Excel(XlCall.xlfStdeva, rangeRef);

public static readonly int xlfVara = 367;
// 工作表函数, 计算样本方差(包括逻辑值和文本)
// object varA = XlCall.Excel(XlCall.xlfVara, rangeRef);

public static readonly int xlfBahttext = 368;
// 工作表函数, 将数字转换为泰语文本
// object bahtText = XlCall.Excel(XlCall.xlfBahttext, number);

public static readonly int xlfThaidayofweek = 369;
// 工作表函数, 返回泰语星期几
// object thaiDay = XlCall.Excel(XlCall.xlfThaidayofweek, date);

public static readonly int xlfThaidigit = 370;
// 工作表函数, 将阿拉伯数字转换为泰语数字
// object thaiDigit = XlCall.Excel(XlCall.xlfThaidigit, number);

public static readonly int xlfThaimonthofyear = 371;
// 工作表函数, 返回泰语月份
// object thaiMonth = XlCall.Excel(XlCall.xlfThaimonthofyear, date);

public static readonly int xlfThainumsound = 372;
// 工作表函数, 返回泰语数字的发音
// object thaiNumSound = XlCall.Excel(XlCall.xlfThainumsound, number);

public static readonly int xlfThainumstring = 373;
// 工作表函数, 将数字转换为泰语数字文本
// object thaiNumString = XlCall.Excel(XlCall.xlfThainumstring, number);

public static readonly int xlfThaistringlength = 374;
// 工作表函数, 返回泰语文本长度
// object thaiStrLength = XlCall.Excel(XlCall.xlfThaistringlength, text);

public static readonly int xlfIsthaidigit = 375;
// 工作表函数, 判断是否为泰语数字
// bool isThaiDigit = (bool)XlCall.Excel(XlCall.xlfIsthaidigit, text);

public static readonly int xlfRoundbahtdown = 376;
// 工作表函数, 向下舍入泰铢
// object roundBahtDown = XlCall.Excel(XlCall.xlfRoundbahtdown, number);

public static readonly int xlfRoundbahtup = 377;
// 工作表函数, 向上舍入泰铢
// object roundBahtUp = XlCall.Excel(XlCall.xlfRoundbahtup, number);

public static readonly int xlfThaiyear = 378;
// 工作表函数, 返回泰语年份
// object thaiYear = XlCall.Excel(XlCall.xlfThaiyear, date);

public static readonly int xlfRtd = 379;
// 工作表函数, 从实时数据服务器检索数据
// object realTimeData = XlCall.Excel(XlCall.xlfRtd, progID, server, topic1, ...);

public static readonly int xlfCubevalue = 380;
// 工作表函数, 从多维数据集中返回值
// object cubeValue = XlCall.Excel(XlCall.xlfCubevalue, connection, memberExpression, ...);

public static readonly int xlfCubemember = 381;
// 工作表函数, 返回多维数据集中的成员或元组
// object cubeMember = XlCall.Excel(XlCall.xlfCubemember, connection, memberExpression, caption);

public static readonly int xlfCubememberproperty = 382;
// 工作表函数, 返回多维数据集成员属性的值
// object memberProperty = XlCall.Excel(XlCall.xlfCubememberproperty, connection, memberExpression, property);

public static readonly int xlfCuberankedmember = 383;
// 工作表函数, 返回多维数据集中排名第n的成员
// object rankedMember = XlCall.Excel(XlCall.xlfCuberankedmember, connection, setExpression, rank, caption);

public static readonly int xlfHex2bin = 384;
// 工作表函数, 将十六进制数转换为二进制数
// object binaryNumber = XlCall.Excel(XlCall.xlfHex2bin, number, places);

public static readonly int xlfHex2dec = 385;
// 工作表函数, 将十六进制数转换为十进制数
// object decimalNumber = XlCall.Excel(XlCall.xlfHex2dec, number);

public static readonly int xlfHex2oct = 386;
// 工作表函数, 将十六进制数转换为八进制数
// object octalNumber = XlCall.Excel(XlCall.xlfHex2oct, number, places);

public static readonly int xlfDec2bin = 387;
// 工作表函数, 将十进制数转换为二进制数
// object binaryNumber = XlCall.Excel(XlCall.xlfDec2bin, number, places);

public static readonly int xlfDec2hex = 388;
// 工作表函数, 将十进制数转换为十六进制数
// object hexNumber = XlCall.Excel(XlCall.xlfDec2hex, number, places);

public static readonly int xlfDec2oct = 389;
// 工作表函数, 将十进制数转换为八进制数
// object octalNumber = XlCall.Excel(XlCall.xlfDec2oct, number, places);

public static readonly int xlfOct2bin = 390;
// 工作表函数, 将八进制数转换为二进制数
// object binaryNumber = XlCall.Excel(XlCall.xlfOct2bin, number, places);

public static readonly int xlfOct2hex = 391;
// 工作表函数, 将八进制数转换为十六进制数
// object hexNumber = XlCall.Excel(XlCall.xlfOct2hex, number, places);

public static readonly int xlfOct2dec = 392;
// 工作表函数, 将八进制数转换为十进制数
// object decimalNumber = XlCall.Excel(XlCall.xlfOct2dec, number);

public static readonly int xlfBin2dec = 393;
// 工作表函数, 将二进制数转换为十进制数
// object decimalNumber = XlCall.Excel(XlCall.xlfBin2dec, number);

public static readonly int xlfBin2oct = 394;
// 工作表函数, 将二进制数转换为八进制数
// object octalNumber = XlCall.Excel(XlCall.xlfBin2oct, number, places);

public static readonly int xlfBin2hex = 395;
// 工作表函数, 将二进制数转换为十六进制数
// object hexNumber = XlCall.Excel(XlCall.xlfBin2hex, number, places);

public static readonly int xlfImsub = 396;
// 工作表函数, 计算两个复数的差
// object complexDiff = XlCall.Excel(XlCall.xlfImsub, inumber1, inumber2);

public static readonly int xlfImdiv = 397;
// 工作表函数, 计算两个复数的商
// object complexQuotient = XlCall.Excel(XlCall.xlfImdiv, inumber1, inumber2);

public static readonly int xlfImpower = 398;
// 工作表函数, 计算复数的整数幂
// object complexPower = XlCall.Excel(XlCall.xlfImpower, inumber, number);

public static readonly int xlfImabs = 399;
// 工作表函数, 计算复数的绝对值(模)
// object complexAbs = XlCall.Excel(XlCall.xlfImabs, inumber);

public static readonly int xlfImsqrt = 400;
// 工作表函数, 计算复数的平方根
// object complexSqrt = XlCall.Excel(XlCall.xlfImsqrt, inumber);

public static readonly int xlfImln = 401;
// 工作表函数, 计算复数的自然对数
// object complexLn = XlCall.Excel(XlCall.xlfImln, inumber);

public static readonly int xlfImlog2 = 402;
// 工作表函数, 计算复数以2为底的对数
// object complexLog2 = XlCall.Excel(XlCall.xlfImlog2, inumber);

public static readonly int xlfImlog10 = 403;
// 工作表函数, 计算复数以10为底的对数
// object complexLog10 = XlCall.Excel(XlCall.xlfImlog10, inumber);

public static readonly int xlfImsin = 404;
// 工作表函数, 计算复数的正弦值
// object complexSin = XlCall.Excel(XlCall.xlfImsin, inumber);

public static readonly int xlfImcos = 405;
// 工作表函数, 计算复数的余弦值
// object complexCos = XlCall.Excel(XlCall.xlfImcos, inumber);

public static readonly int xlfImexp = 406;
// 工作表函数, 计算复数的指数
// object complexExp = XlCall.Excel(XlCall.xlfImexp, inumber);

public static readonly int xlfImargument = 407;
// 工作表函数, 计算复数的幅角(θ)
// object complexArgument = XlCall.Excel(XlCall.xlfImargument, inumber);

public static readonly int xlfImconjugate = 408;
// 工作表函数, 计算复数的共轭复数
// object complexConjugate = XlCall.Excel(XlCall.xlfImconjugate, inumber);

public static readonly int xlfImaginary = 409;
// 工作表函数, 提取复数的虚部系数
// object imaginaryPart = XlCall.Excel(XlCall.xlfImaginary, inumber);

public static readonly int xlfImreal = 410;
// 工作表函数, 提取复数的实部系数
// object realPart = XlCall.Excel(XlCall.xlfImreal, inumber);

public static readonly int xlfComplex = 411;
// 工作表函数, 创建复数
// object complexNumber = XlCall.Excel(XlCall.xlfComplex, realNum, iNum, suffix);

public static readonly int xlfImsum = 412;
// 工作表函数, 计算多个复数的和
// object complexSum = XlCall.Excel(XlCall.xlfImsum, inumber1, inumber2, ...);

public static readonly int xlfImproduct = 413;
// 工作表函数, 计算多个复数的乘积
// object complexProduct = XlCall.Excel(XlCall.xlfImproduct, inumber1, inumber2, ...);

public static readonly int xlfSeriessum = 414;
// 工作表函数, 计算幂级数的和
// object seriesSum = XlCall.Excel(XlCall.xlfSeriessum, x, n, m, coefficients);

public static readonly int xlfFactdouble = 415;
// 工作表函数, 计算双倍阶乘
// object doubleFactorial = XlCall.Excel(XlCall.xlfFactdouble, number);

public static readonly int xlfSqrtpi = 416;
// 工作表函数, 计算(number * π)的平方根
// object sqrtPi = XlCall.Excel(XlCall.xlfSqrtpi, number);

public static readonly int xlfQuotient = 417;
// 工作表函数, 返回两数相除的整数部分
// object integerQuotient = XlCall.Excel(XlCall.xlfQuotient, numerator, denominator);

public static readonly int xlfDelta = 418;
// 工作表函数, 检验两个值是否相等
// object delta = XlCall.Excel(XlCall.xlfDelta, number1, number2);

public static readonly int xlfGestep = 419;
// 工作表函数, 检验某值是否大于等于阈值
// object geStep = XlCall.Excel(XlCall.xlfGestep, number, step);

public static readonly int xlfIseven = 420;
// 工作表函数, 判断数字是否为偶数
// bool isEven = (bool)XlCall.Excel(XlCall.xlfIseven, number);

public static readonly int xlfIsodd = 421;
// 工作表函数, 判断数字是否为奇数
// bool isOdd = (bool)XlCall.Excel(XlCall.xlfIsodd, number);

public static readonly int xlfMround = 422;
// 工作表函数, 按指定基数舍入数字
// object mRound = XlCall.Excel(XlCall.xlfMround, number, multiple);

public static readonly int xlfErf = 423;
// 工作表函数, 计算误差函数
// object errorFunction = XlCall.Excel(XlCall.xlfErf, lowerLimit, upperLimit);

public static readonly int xlfErfc = 424;
// 工作表函数, 计算补余误差函数
// object complementaryErrorFunction = XlCall.Excel(XlCall.xlfErfc, x);

public static readonly int xlfBesselj = 425;
// 工作表函数, 计算贝塞尔函数Jn(x)
// object besselJ = XlCall.Excel(XlCall.xlfBesselj, x, n);

public static readonly int xlfBesselk = 426;
// 工作表函数, 计算修正贝塞尔函数Kn(x)
// object besselK = XlCall.Excel(XlCall.xlfBesselk, x, n);

public static readonly int xlfBessely = 427;
// 工作表函数, 计算贝塞尔函数Yn(x)
// object besselY = XlCall.Excel(XlCall.xlfBessely, x, n);
public static readonly int xlfBesseli = 428;
// 工作表函数, 计算修正贝塞尔函数In(x)
// object besselI = XlCall.Excel(XlCall.xlfBesseli, x, n);

public static readonly int xlfXirr = 429;
// 工作表函数, 计算不定期现金流的内部收益率
// object xirr = XlCall.Excel(XlCall.xlfXirr, values, dates, guess);

public static readonly int xlfXnpv = 430;
// 工作表函数, 计算不定期现金流的净现值
// object xnpv = XlCall.Excel(XlCall.xlfXnpv, rate, values, dates);

public static readonly int xlfPricemat = 431;
// 工作表函数, 计算到期付息证券的价格
// object priceMat = XlCall.Excel(XlCall.xlfPricemat, settlement, maturity, issue, rate, yld, basis);

public static readonly int xlfYieldmat = 432;
// 工作表函数, 计算到期付息证券的年收益率
// object yieldMat = XlCall.Excel(XlCall.xlfYieldmat, settlement, maturity, issue, rate, pr, basis);

public static readonly int xlfIntrate = 433;
// 工作表函数, 计算一次性付息证券的利率
// object intRate = XlCall.Excel(XlCall.xlfIntrate, settlement, maturity, investment, redemption, basis);

public static readonly int xlfReceived = 434;
// 工作表函数, 计算一次性付息证券的到期收回金额
// object received = XlCall.Excel(XlCall.xlfReceived, settlement, maturity, investment, discount, basis);

public static readonly int xlfDisc = 435;
// 工作表函数, 计算证券的贴现率
// object discountRate = XlCall.Excel(XlCall.xlfDisc, settlement, maturity, pr, redemption, basis);

public static readonly int xlfPricedisc = 436;
// 工作表函数, 计算贴现证券的价格
// object priceDisc = XlCall.Excel(XlCall.xlfPricedisc, settlement, maturity, discount, redemption, basis);

public static readonly int xlfYielddisc = 437;
// 工作表函数, 计算贴现证券的年收益率
// object yieldDisc = XlCall.Excel(XlCall.xlfYielddisc, settlement, maturity, pr, redemption, basis);

public static readonly int xlfTbilleq = 438;
// 工作表函数, 将短期国库券的收益率转换为债券等效收益率
// object tbillEq = XlCall.Excel(XlCall.xlfTbilleq, settlement, maturity, discount);

public static readonly int xlfTbillprice = 439;
// 工作表函数, 计算短期国库券的价格
// object tbillPrice = XlCall.Excel(XlCall.xlfTbillprice, settlement, maturity, discount);

public static readonly int xlfTbillyield = 440;
// 工作表函数, 计算短期国库券的收益率
// object tbillYield = XlCall.Excel(XlCall.xlfTbillyield, settlement, maturity, pr);

public static readonly int xlfPrice = 441;
// 工作表函数, 计算定期付息证券的价格
// object price = XlCall.Excel(XlCall.xlfPrice, settlement, maturity, rate, yld, redemption, frequency, basis);

public static readonly int xlfYield = 442;
// 工作表函数, 计算定期付息证券的收益率
// object yield = XlCall.Excel(XlCall.xlfYield, settlement, maturity, rate, pr, redemption, frequency, basis);

public static readonly int xlfDollarde = 443;
// 工作表函数, 将分数价格转换为小数价格
// object decimalPrice = XlCall.Excel(XlCall.xlfDollarde, fractionalDollar, fraction);

public static readonly int xlfDollarfr = 444;
// 工作表函数, 将小数价格转换为分数价格
// object fractionalPrice = XlCall.Excel(XlCall.xlfDollarfr, decimalDollar, fraction);

public static readonly int xlfNominal = 445;
// 工作表函数, 计算名义年利率
// object nominalRate = XlCall.Excel(XlCall.xlfNominal, effectRate, npery);

public static readonly int xlfEffect = 446;
// 工作表函数, 计算实际年利率
// object effectRate = XlCall.Excel(XlCall.xlfEffect, nominalRate, npery);

public static readonly int xlfCumprinc = 447;
// 工作表函数, 计算贷款在两个期间之间累计支付的本金
// object cumPrinc = XlCall.Excel(XlCall.xlfCumprinc, rate, nper, pv, startPeriod, endPeriod, type);

public static readonly int xlfCumipmt = 448;
// 工作表函数, 计算贷款在两个期间之间累计支付的利息
// object cumIpmt = XlCall.Excel(XlCall.xlfCumipmt, rate, nper, pv, startPeriod, endPeriod, type);

public static readonly int xlfEdate = 449;
// 工作表函数, 返回指定月数之前或之后的日期
// object futureDate = XlCall.Excel(XlCall.xlfEdate, startDate, months);

public static readonly int xlfEomonth = 450;
// 工作表函数, 返回指定月数之前或之后的月份的最后一天
// object endOfMonth = XlCall.Excel(XlCall.xlfEomonth, startDate, months);

public static readonly int xlfYearfrac = 451;
// 工作表函数, 计算两个日期之间的天数占全年天数的比例
// object yearFraction = XlCall.Excel(XlCall.xlfYearfrac, startDate, endDate, basis);

public static readonly int xlfCoupdaybs = 452;
// 工作表函数, 计算从付息期开始到结算日之间的天数
// object coupDaysBS = XlCall.Excel(XlCall.xlfCoupdaybs, settlement, maturity, frequency, basis);

public static readonly int xlfCoupdays = 453;
// 工作表函数, 计算包含结算日的付息期天数
// object coupDays = XlCall.Excel(XlCall.xlfCoupdays, settlement, maturity, frequency, basis);

public static readonly int xlfCoupdaysnc = 454;
// 工作表函数, 计算从结算日到下一付息日之间的天数
// object coupDaysNC = XlCall.Excel(XlCall.xlfCoupdaysnc, settlement, maturity, frequency, basis);

public static readonly int xlfCoupncd = 455;
// 工作表函数, 计算结算日之后的下一付息日
// object coupNCD = XlCall.Excel(XlCall.xlfCoupncd, settlement, maturity, frequency, basis);

public static readonly int xlfCoupnum = 456;
// 工作表函数, 计算结算日与到期日之间的付息次数
// object coupNum = XlCall.Excel(XlCall.xlfCoupnum, settlement, maturity, frequency, basis);

public static readonly int xlfCouppcd = 457;
// 工作表函数, 计算结算日之前的上一付息日
// object coupPCD = XlCall.Excel(XlCall.xlfCouppcd, settlement, maturity, frequency, basis);

public static readonly int xlfDuration = 458;
// 工作表函数, 计算定期付息证券的麦考利久期
// object duration = XlCall.Excel(XlCall.xlfDuration, settlement, maturity, coupon, yld, frequency, basis);

public static readonly int xlfMduration = 459;
// 工作表函数, 计算定期付息证券的修正久期
// object modDuration = XlCall.Excel(XlCall.xlfMduration, settlement, maturity, coupon, yld, frequency, basis);

public static readonly int xlfOddlprice = 460;
// 工作表函数, 计算末期付息日不固定的长期证券的价格
// object oddLPrice = XlCall.Excel(XlCall.xlfOddlprice, settlement, maturity, lastInterest, rate, yld, redemption, frequency, basis);

public static readonly int xlfOddlyield = 461;
// 工作表函数, 计算末期付息日不固定的长期证券的收益率
// object oddLYield = XlCall.Excel(XlCall.xlfOddlyield, settlement, maturity, lastInterest, rate, pr, redemption, frequency, basis);

public static readonly int xlfOddfprice = 462;
// 工作表函数, 计算首期付息日不固定的长期证券的价格
// object oddFPrice = XlCall.Excel(XlCall.xlfOddfprice, settlement, maturity, issue, firstCoupon, rate, yld, redemption, frequency, basis);

public static readonly int xlfOddfyield = 463;
// 工作表函数, 计算首期付息日不固定的长期证券的收益率
// object oddFYield = XlCall.Excel(XlCall.xlfOddfyield, settlement, maturity, issue, firstCoupon, rate, pr, redemption, frequency, basis);

public static readonly int xlfRandbetween = 464;
// 工作表函数, 返回指定范围之间的随机整数
// object randomInt = XlCall.Excel(XlCall.xlfRandbetween, bottom, top);

public static readonly int xlfWeeknum = 465;
// 工作表函数, 返回一年中的周数
// object weekNum = XlCall.Excel(XlCall.xlfWeeknum, serialNum, returnType);

public static readonly int xlfAmordegrc = 466;
// 工作表函数, 计算每个结算期间的折旧值(法国会计系统)
// object amorDegrc = XlCall.Excel(XlCall.xlfAmordegrc, cost, datePurchased, firstPeriod, salvage, period, rate, basis);

public static readonly int xlfAmorlinc = 467;
// 工作表函数, 计算每个结算期间的折旧值(法国会计系统)
// object amorLinc = XlCall.Excel(XlCall.xlfAmorlinc, cost, datePurchased, firstPeriod, salvage, period, rate, basis);

public static readonly int xlfConvert = 468;
// 工作表函数, 将数字从一种度量系统转换为另一种
// object converted = XlCall.Excel(XlCall.xlfConvert, number, fromUnit, toUnit);

public static readonly int xlfAccrint = 469;
// 工作表函数, 计算定期付息证券的应计利息
// object accrInt = XlCall.Excel(XlCall.xlfAccrint, issue, firstInterest, settlement, rate, par, frequency, basis);

public static readonly int xlfAccrintm = 470;
// 工作表函数, 计算到期付息证券的应计利息
// object accrIntM = XlCall.Excel(XlCall.xlfAccrintm, issue, settlement, rate, par, basis);

public static readonly int xlfWorkday = 471;
// 工作表函数, 返回指定工作日数之前或之后的日期
// object workdayDate = XlCall.Excel(XlCall.xlfWorkday, startDate, days, holidays);

public static readonly int xlfNetworkdays = 472;
// 工作表函数, 计算两个日期之间的工作日天数
// object networkDays = XlCall.Excel(XlCall.xlfNetworkdays, startDate, endDate, holidays);

public static readonly int xlfGcd = 473;
// 工作表函数, 计算最大公约数
// object greatestCommonDivisor = XlCall.Excel(XlCall.xlfGcd, number1, number2, ...);

public static readonly int xlfMultinomial = 474;
// 工作表函数, 计算多项分布
// object multinomial = XlCall.Excel(XlCall.xlfMultinomial, number1, number2, ...);

public static readonly int xlfLcm = 475;
// 工作表函数, 计算最小公倍数
// object leastCommonMultiple = XlCall.Excel(XlCall.xlfLcm, number1, number2, ...);

public static readonly int xlfFvschedule = 476;
// 工作表函数, 计算一系列复利后的未来值
// object fvSchedule = XlCall.Excel(XlCall.xlfFvschedule, principal, schedule);

public static readonly int xlfCubekpimember = 477;
// 工作表函数, 返回KPI属性并在单元格中显示KPI名称
// object kpiMember = XlCall.Excel(XlCall.xlfCubekpimember, connection, kpiName, kpiProperty, caption);

public static readonly int xlfCubeset = 478;
// 工作表函数, 定义计算后的成员或集合
// object cubeSet = XlCall.Excel(XlCall.xlfCubeset, connection, setExpression, caption, sortOrder, sortBy);

public static readonly int xlfCubesetcount = 479;
// 工作表函数, 返回集合中的项目数
// object cubeSetCount = XlCall.Excel(XlCall.xlfCubesetcount, set);

public static readonly int xlfIferror = 480;
// 工作表函数, 如果公式计算错误则返回指定值，否则返回公式结果
// object ifError = XlCall.Excel(XlCall.xlfIferror, value, valueIfError);

public static readonly int xlfCountifs = 481;
// 工作表函数, 统计满足多个条件的单元格数量
// object countIfs = XlCall.Excel(XlCall.xlfCountifs, criteriaRange1, criteria1, criteriaRange2, criteria2, ...);

public static readonly int xlfSumifs = 482;
// 工作表函数, 对满足多个条件的单元格求和
// object sumIfs = XlCall.Excel(XlCall.xlfSumifs, sumRange, criteriaRange1, criteria1, criteriaRange2, criteria2, ...);

public static readonly int xlfAverageif = 483;
// 工作表函数, 计算满足条件的单元格的平均值
// object averageIf = XlCall.Excel(XlCall.xlfAverageif, range, criteria, averageRange);

public static readonly int xlfAverageifs = 484;
// 工作表函数, 计算满足多个条件的单元格的平均值
// object averageIfs = XlCall.Excel(XlCall.xlfAverageifs, averageRange, criteriaRange1, criteria1, criteriaRange2, criteria2, ...);

public static readonly int xlfAggregate = 485;
// 工作表函数, 返回列表或数据库中的聚合值
// object aggregate = XlCall.Excel(XlCall.xlfAggregate, functionNum, options, ref1, ref2, ...);

public static readonly int xlfBinom_dist = 486;
// 工作表函数, 计算二项分布(新函数名)
// object binomDist = XlCall.Excel(XlCall.xlfBinom_dist, numberS, trials, probabilityS, cumulative);

public static readonly int xlfBinom_inv = 487;
// 工作表函数, 计算二项分布的逆函数(新函数名)
// object binomInv = XlCall.Excel(XlCall.xlfBinom_inv, trials, probabilityS, alpha);

public static readonly int xlfConfidence_norm = 488;
// 工作表函数, 使用正态分布计算置信区间(新函数名)
// object confidenceNorm = XlCall.Excel(XlCall.xlfConfidence_norm, alpha, standardDev, size);

public static readonly int xlfConfidence_t = 489;
// 工作表函数, 使用t分布计算置信区间(新函数名)
// object confidenceT = XlCall.Excel(XlCall.xlfConfidence_t, alpha, standardDev, size);

public static readonly int xlfChisq_test = 490;
// 工作表函数, 计算独立性检验的卡方检验值(新函数名)
// object chiSqTest = XlCall.Excel(XlCall.xlfChisq_test, actualRange, expectedRange);

public static readonly int xlfF_test = 491;
// 工作表函数, 计算F检验结果(新函数名)
// object fTest = XlCall.Excel(XlCall.xlfF_test, array1, array2);

public static readonly int xlfCovariance_p = 492;
// 工作表函数, 计算总体协方差(新函数名)
// object covarianceP = XlCall.Excel(XlCall.xlfCovariance_p, array1, array2);

public static readonly int xlfCovariance_s = 493;
// 工作表函数, 计算样本协方差(新函数名)
// object covarianceS = XlCall.Excel(XlCall.xlfCovariance_s, array1, array2);

public static readonly int xlfExpon_dist = 494;
// 工作表函数, 计算指数分布(新函数名)
// object exponDist = XlCall.Excel(XlCall.xlfExpon_dist, x, lambda, cumulative);

public static readonly int xlfGamma_dist = 495;
// 工作表函数, 计算伽马分布(新函数名)
// object gammaDist = XlCall.Excel(XlCall.xlfGamma_dist, x, alpha, beta, cumulative);

public static readonly int xlfGamma_inv = 496;
// 工作表函数, 计算伽马分布的逆函数(新函数名)
// object gammaInv = XlCall.Excel(XlCall.xlfGamma_inv, probability, alpha, beta);

public static readonly int xlfMode_mult = 497;
// 工作表函数, 返回数据集中出现频率最高的值的数组(新函数名)
// object modeMult = XlCall.Excel(XlCall.xlfMode_mult, rangeRef);

public static readonly int xlfMode_sngl = 498;
// 工作表函数, 返回数据集中出现频率最高的值(新函数名)
// object modeSngl = XlCall.Excel(XlCall.xlfMode_sngl, rangeRef);

public static readonly int xlfNorm_dist = 499;
// 工作表函数, 计算正态分布(新函数名)
// object normDist = XlCall.Excel(XlCall.xlfNorm_dist, x, mean, standardDev, cumulative);

public static readonly int xlfNorm_inv = 500;
// 工作表函数, 计算正态分布的逆函数(新函数名)
// object normInv = XlCall.Excel(XlCall.xlfNorm_inv, probability, mean, standardDev);

public static readonly int xlfPercentile_exc = 501;
// 工作表函数, 返回数据集的第k个百分点的值(排除0和1)
// object percentileExc = XlCall.Excel(XlCall.xlfPercentile_exc, array, k);

public static readonly int xlfPercentile_inc = 502;
// 工作表函数, 返回数据集的第k个百分点的值(包含0和1)
// object percentileInc = XlCall.Excel(XlCall.xlfPercentile_inc, array, k);

public static readonly int xlfPercentrank_exc = 503;
// 工作表函数, 返回数据集中值的百分比排位(排除0和1)
// object percentRankExc = XlCall.Excel(XlCall.xlfPercentrank_exc, array, x, significance);

public static readonly int xlfPercentrank_inc = 504;
// 工作表函数, 返回数据集中值的百分比排位(包含0和1)
// object percentRankInc = XlCall.Excel(XlCall.xlfPercentrank_inc, array, x, significance);

public static readonly int xlfPoisson_dist = 505;
// 工作表函数, 计算泊松分布(新函数名)
// object poissonDist = XlCall.Excel(XlCall.xlfPoisson_dist, x, mean, cumulative);

public static readonly int xlfQuartile_exc = 506;
// 工作表函数, 返回数据集的四分位数(排除0和4)
// object quartileExc = XlCall.Excel(XlCall.xlfQuartile_exc, array, quart);

public static readonly int xlfQuartile_inc = 507;
// 工作表函数, 返回数据集的四分位数(包含0和4)
// object quartileInc = XlCall.Excel(XlCall.xlfQuartile_inc, array, quart);

public static readonly int xlfRank_avg = 508;
// 工作表函数, 返回数字在列表中的排位(平均值排位法)
// object rankAvg = XlCall.Excel(XlCall.xlfRank_avg, number, ref, order);

public static readonly int xlfRank_eq = 509;
// 工作表函数, 返回数字在列表中的排位(相等值排位法)
// object rankEq = XlCall.Excel(XlCall.xlfRank_eq, number, ref, order);

public static readonly int xlfStdev_s = 510;
// 工作表函数, 计算样本标准差(新函数名)
// object stdevS = XlCall.Excel(XlCall.xlfStdev_s, rangeRef);

public static readonly int xlfStdev_p = 511;
// 工作表函数, 计算总体标准差(新函数名)
// object stdevP = XlCall.Excel(XlCall.xlfStdev_p, rangeRef);

public static readonly int xlfT_dist = 512;
// 工作表函数, 计算t分布(左尾)(新函数名)
// object tDist = XlCall.Excel(XlCall.xlfT_dist, x, degreesFreedom, cumulative);

    public static readonly int xlfT_dist_2t = 513;
// 工作表函数, 计算t分布(双尾)(新函数名)
// object tDist2T = XlCall.Excel(XlCall.xlfT_dist_2t, x, degreesFreedom);

public static readonly int xlfT_dist_rt = 514;
// 工作表函数, 计算t分布(右尾)(新函数名)
// object tDistRT = XlCall.Excel(XlCall.xlfT_dist_rt, x, degreesFreedom);

public static readonly int xlfT_inv = 515;
// 工作表函数, 计算t分布的逆函数(左尾)(新函数名)
// object tInv = XlCall.Excel(XlCall.xlfT_inv, probability, degreesFreedom);

public static readonly int xlfT_inv_2t = 516;
// 工作表函数, 计算t分布的逆函数(双尾)(新函数名)
// object tInv2T = XlCall.Excel(XlCall.xlfT_inv_2t, probability, degreesFreedom);

public static readonly int xlfVar_s = 517;
// 工作表函数, 计算样本方差(新函数名)
// object varS = XlCall.Excel(XlCall.xlfVar_s, rangeRef);

public static readonly int xlfVar_p = 518;
// 工作表函数, 计算总体方差(新函数名)
// object varP = XlCall.Excel(XlCall.xlfVar_p, rangeRef);

public static readonly int xlfWeibull_dist = 519;
// 工作表函数, 计算威布尔分布(新函数名)
// object weibullDist = XlCall.Excel(XlCall.xlfWeibull_dist, x, alpha, beta, cumulative);

public static readonly int xlfNetworkdays_intl = 520;
// 工作表函数, 计算两个日期之间的工作日天数(自定义周末)
// object networkDaysIntl = XlCall.Excel(XlCall.xlfNetworkdays_intl, startDate, endDate, weekend, holidays);

public static readonly int xlfWorkday_intl = 521;
// 工作表函数, 返回指定工作日数之前或之后的日期(自定义周末)
// object workdayIntl = XlCall.Excel(XlCall.xlfWorkday_intl, startDate, days, weekend, holidays);

public static readonly int xlfEcma_ceiling = 522;
// 工作表函数, 向上舍入到最接近的整数或指定基数的倍数(ECMA标准)
// object ecmaCeiling = XlCall.Excel(XlCall.xlfEcma_ceiling, number, significance);

public static readonly int xlfIso_ceiling = 523;
// 工作表函数, 向上舍入到最接近的整数或指定基数的倍数(ISO标准)
// object isoCeiling = XlCall.Excel(XlCall.xlfIso_ceiling, number, significance);

public static readonly int xlfBeta_dist = 525;
// 工作表函数, 计算Beta分布(新函数名)
// object betaDist = XlCall.Excel(XlCall.xlfBeta_dist, x, alpha, beta, cumulative, a, b);

public static readonly int xlfBeta_inv = 526;
// 工作表函数, 计算Beta分布的逆函数(新函数名)
// object betaInv = XlCall.Excel(XlCall.xlfBeta_inv, probability, alpha, beta, a, b);

public static readonly int xlfChisq_dist = 527;
// 工作表函数, 计算卡方分布(左尾)(新函数名)
// object chiSqDist = XlCall.Excel(XlCall.xlfChisq_dist, x, degreesFreedom, cumulative);

public static readonly int xlfChisq_dist_rt = 528;
// 工作表函数, 计算卡方分布(右尾)(新函数名)
// object chiSqDistRT = XlCall.Excel(XlCall.xlfChisq_dist_rt, x, degreesFreedom);

public static readonly int xlfChisq_inv = 529;
// 工作表函数, 计算卡方分布的逆函数(左尾)(新函数名)
// object chiSqInv = XlCall.Excel(XlCall.xlfChisq_inv, probability, degreesFreedom);

public static readonly int xlfChisq_inv_rt = 530;
// 工作表函数, 计算卡方分布的逆函数(右尾)(新函数名)
// object chiSqInvRT = XlCall.Excel(XlCall.xlfChisq_inv_rt, probability, degreesFreedom);

public static readonly int xlfF_dist = 531;
// 工作表函数, 计算F分布(左尾)(新函数名)
// object fDist = XlCall.Excel(XlCall.xlfF_dist, x, degreesFreedom1, degreesFreedom2, cumulative);

public static readonly int xlfF_dist_rt = 532;
// 工作表函数, 计算F分布(右尾)(新函数名)
// object fDistRT = XlCall.Excel(XlCall.xlfF_dist_rt, x, degreesFreedom1, degreesFreedom2);

public static readonly int xlfF_inv = 533;
// 工作表函数, 计算F分布的逆函数(左尾)(新函数名)
// object fInv = XlCall.Excel(XlCall.xlfF_inv, probability, degreesFreedom1, degreesFreedom2);

public static readonly int xlfF_inv_rt = 534;
// 工作表函数, 计算F分布的逆函数(右尾)(新函数名)
// object fInvRT = XlCall.Excel(XlCall.xlfF_inv_rt, probability, degreesFreedom1, degreesFreedom2);

public static readonly int xlfHypgeom_dist = 535;
// 工作表函数, 计算超几何分布(新函数名)
// object hypgeomDist = XlCall.Excel(XlCall.xlfHypgeom_dist, sampleS, numberSample, populationS, numberPopulation);

public static readonly int xlfLognorm_dist = 536;
// 工作表函数, 计算对数正态分布(新函数名)
// object lognormDist = XlCall.Excel(XlCall.xlfLognorm_dist, x, mean, standardDev, cumulative);

public static readonly int xlfLognorm_inv = 537;
// 工作表函数, 计算对数正态分布的逆函数(新函数名)
// object lognormInv = XlCall.Excel(XlCall.xlfLognorm_inv, probability, mean, standardDev);

public static readonly int xlfNegbinom_dist = 538;
// 工作表函数, 计算负二项分布(新函数名)
// object negbinomDist = XlCall.Excel(XlCall.xlfNegbinom_dist, numberF, numberS, probabilityS);

public static readonly int xlfNorm_s_dist = 539;
// 工作表函数, 计算标准正态分布(新函数名)
// object normSDist = XlCall.Excel(XlCall.xlfNorm_s_dist, z, cumulative);

public static readonly int xlfNorm_s_inv = 540;
// 工作表函数, 计算标准正态分布的逆函数(新函数名)
// object normSInv = XlCall.Excel(XlCall.xlfNorm_s_inv, probability);

public static readonly int xlfT_test = 541;
// 工作表函数, 计算t检验结果(新函数名)
// object tTest = XlCall.Excel(XlCall.xlfT_test, array1, array2, tails, type);

public static readonly int xlfZ_test = 542;
// 工作表函数, 计算Z检验结果(新函数名)
// object zTest = XlCall.Excel(XlCall.xlfZ_test, array, x, sigma);

public static readonly int xlfErf_precise = 543;
// 工作表函数, 计算误差函数(高精度版本)
// object erfPrecise = XlCall.Excel(XlCall.xlfErf_precise, x);

public static readonly int xlfErfc_precise = 544;
// 工作表函数, 计算补余误差函数(高精度版本)
// object erfcPrecise = XlCall.Excel(XlCall.xlfErfc_precise, x);

public static readonly int xlfGammaln_precise = 545;
// 工作表函数, 计算伽马函数的自然对数(高精度版本)
// object gammaLnPrecise = XlCall.Excel(XlCall.xlfGammaln_precise, x);

public static readonly int xlfCeiling_precise = 546;
// 工作表函数, 向上舍入到最接近的整数或指定基数的倍数(高精度)
// object ceilingPrecise = XlCall.Excel(XlCall.xlfCeiling_precise, number, significance);

public static readonly int xlfFloor_precise = 547;
// 工作表函数, 向下舍入到最接近的整数或指定基数的倍数(高精度)
// object floorPrecise = XlCall.Excel(XlCall.xlfFloor_precise, number, significance);

public static readonly int xlfAcot = 548;
// 工作表函数, 计算反余切值
// object acotValue = XlCall.Excel(XlCall.xlfAcot, number);

public static readonly int xlfAcoth = 549;
// 工作表函数, 计算反双曲余切值
// object acothValue = XlCall.Excel(XlCall.xlfAcoth, number);

public static readonly int xlfCot = 550;
// 工作表函数, 计算余切值
// object cotValue = XlCall.Excel(XlCall.xlfCot, angle);

public static readonly int xlfCoth = 551;
// 工作表函数, 计算双曲余切值
// object cothValue = XlCall.Excel(XlCall.xlfCoth, angle);

public static readonly int xlfCsc = 552;
// 工作表函数, 计算余割值
// object cscValue = XlCall.Excel(XlCall.xlfCsc, angle);

public static readonly int xlfCsch = 553;
// 工作表函数, 计算双曲余割值
// object cschValue = XlCall.Excel(XlCall.xlfCsch, angle);

public static readonly int xlfSec = 554;
// 工作表函数, 计算正割值
// object secValue = XlCall.Excel(XlCall.xlfSec, angle);

public static readonly int xlfSech = 555;
// 工作表函数, 计算双曲正割值
// object sechValue = XlCall.Excel(XlCall.xlfSech, angle);

public static readonly int xlfImtan = 556;
// 工作表函数, 计算复数的正切值
// object complexTan = XlCall.Excel(XlCall.xlfImtan, inumber);

    public static readonly int xlfImcot = 557;
// 工作表函数, 计算复数的余切值
// object complexCot = XlCall.Excel(XlCall.xlfImcot, inumber);

public static readonly int xlfImcsc = 558;
// 工作表函数, 计算复数的余割值
// object complexCsc = XlCall.Excel(XlCall.xlfImcsc, inumber);

public static readonly int xlfImcsch = 559;
// 工作表函数, 计算复数的双曲余割值
// object complexCsch = XlCall.Excel(XlCall.xlfImcsch, inumber);

public static readonly int xlfImsec = 560;
// 工作表函数, 计算复数的正割值
// object complexSec = XlCall.Excel(XlCall.xlfImsec, inumber);

public static readonly int xlfImsech = 561;
// 工作表函数, 计算复数的双曲正割值
// object complexSech = XlCall.Excel(XlCall.xlfImsech, inumber);

public static readonly int xlfBitand = 562;
// 工作表函数, 计算两个数的按位与
// object bitwiseAnd = XlCall.Excel(XlCall.xlfBitand, number1, number2);

public static readonly int xlfBitor = 563;
// 工作表函数, 计算两个数的按位或
// object bitwiseOr = XlCall.Excel(XlCall.xlfBitor, number1, number2);

public static readonly int xlfBitxor = 564;
// 工作表函数, 计算两个数的按位异或
// object bitwiseXor = XlCall.Excel(XlCall.xlfBitxor, number1, number2);

public static readonly int xlfBitlshift = 565;
// 工作表函数, 计算按位左移
// object bitwiseLShift = XlCall.Excel(XlCall.xlfBitlshift, number, shiftAmount);

public static readonly int xlfBitrshift = 566;
// 工作表函数, 计算按位右移
// object bitwiseRShift = XlCall.Excel(XlCall.xlfBitrshift, number, shiftAmount);

public static readonly int xlfPermutationa = 567;
// 工作表函数, 计算从对象总数中选取指定数量对象的排列数(允许重复)
// object permutationA = XlCall.Excel(XlCall.xlfPermutationa, number, numberChosen);

public static readonly int xlfCombina = 568;
// 工作表函数, 计算从对象总数中选取指定数量对象的组合数(允许重复)
// object combina = XlCall.Excel(XlCall.xlfCombina, number, numberChosen);

public static readonly int xlfXor = 569;
// 工作表函数, 逻辑异或运算
// object xorResult = XlCall.Excel(XlCall.xlfXor, logical1, logical2, ...);

public static readonly int xlfPduration = 570;
// 工作表函数, 计算投资到达指定值所需的期数
// object pDuration = XlCall.Excel(XlCall.xlfPduration, rate, pv, fv);

public static readonly int xlfBase = 571;
// 工作表函数, 将数字转换为具有给定基数的文本表示
// object baseText = XlCall.Excel(XlCall.xlfBase, number, radix, minLength);

public static readonly int xlfDecimal = 572;
// 工作表函数, 将给定基数文本表示的数字转换为十进制数
// object decimalNumber = XlCall.Excel(XlCall.xlfDecimal, text, radix);

public static readonly int xlfDays = 573;
// 工作表函数, 计算两个日期之间的天数
// object daysBetween = XlCall.Excel(XlCall.xlfDays, endDate, startDate);

public static readonly int xlfBinom_dist_range = 574;
// 工作表函数, 计算二项分布的概率范围
// object binomDistRange = XlCall.Excel(XlCall.xlfBinom_dist_range, trials, probabilityS, numberS, numberS2);

public static readonly int xlfGamma = 575;
// 工作表函数, 计算伽马函数值
// object gammaFunction = XlCall.Excel(XlCall.xlfGamma, x);

public static readonly int xlfSkew_p = 576;
// 工作表函数, 计算基于总体的偏度
// object skewP = XlCall.Excel(XlCall.xlfSkew_p, rangeRef);

public static readonly int xlfGauss = 577;
// 工作表函数, 计算标准正态分布的概率密度函数值
// object gaussValue = XlCall.Excel(XlCall.xlfGauss, z);

public static readonly int xlfPhi = 578;
// 工作表函数, 计算标准正态分布的密度函数值
// object phiValue = XlCall.Excel(XlCall.xlfPhi, x);

public static readonly int xlfRri = 579;
// 工作表函数, 计算投资的等效利率
// object rri = XlCall.Excel(XlCall.xlfRri, nper, pv, fv);

public static readonly int xlfUnichar = 580;
// 工作表函数, 返回Unicode数字对应的字符
// object unicodeChar = XlCall.Excel(XlCall.xlfUnichar, number);

public static readonly int xlfUnicode = 581;
// 工作表函数, 返回字符对应的Unicode数字
// object unicodeNumber = XlCall.Excel(XlCall.xlfUnicode, text);

public static readonly int xlfMunit = 582;
// 工作表函数, 返回指定维度的单位矩阵
// object unitMatrix = XlCall.Excel(XlCall.xlfMunit, dimension);

public static readonly int xlfArabic = 583;
// 工作表函数, 将罗马数字文本转换为阿拉伯数字
// object arabicNumber = XlCall.Excel(XlCall.xlfArabic, text);

public static readonly int xlfIsoweeknum = 584;
// 工作表函数, 返回ISO周编号
// object isoWeekNum = XlCall.Excel(XlCall.xlfIsoweeknum, date);

public static readonly int xlfNumbervalue = 585;
// 工作表函数, 将文本转换为数字(考虑区域设置)
// object numberValue = XlCall.Excel(XlCall.xlfNumbervalue, text, decimalSeparator, groupSeparator);

public static readonly int xlfSheet = 586;
// 工作表函数, 返回引用的工作表编号
// object sheetNumber = XlCall.Excel(XlCall.xlfSheet, value);

public static readonly int xlfSheets = 587;
// 工作表函数, 返回引用中的工作表数量
// object sheetsCount = XlCall.Excel(XlCall.xlfSheets, reference);

public static readonly int xlfFormulatext = 588;
// 工作表函数, 返回指定引用的公式文本
// object formulaText = XlCall.Excel(XlCall.xlfFormulatext, reference);

public static readonly int xlfIsformula = 589;
// 工作表函数, 判断引用是否包含公式
// bool isFormula = (bool)XlCall.Excel(XlCall.xlfIsformula, reference);

public static readonly int xlfIfna = 590;
// 工作表函数, 如果表达式解析为#N/A错误，则返回指定值
// object ifNa = XlCall.Excel(XlCall.xlfIfna, value, valueIfNa);

public static readonly int xlfCeiling_math = 591;
// 工作表函数, 向上舍入到最接近的整数或指定基数的倍数(数学方法)
// object ceilingMath = XlCall.Excel(XlCall.xlfCeiling_math, number, significance, mode);

public static readonly int xlfFloor_math = 592;
// 工作表函数, 向下舍入到最接近的整数或指定基数的倍数(数学方法)
// object floorMath = XlCall.Excel(XlCall.xlfFloor_math, number, significance, mode);

public static readonly int xlfImsinh = 593;
// 工作表函数, 计算复数的双曲正弦值
// object complexSinh = XlCall.Excel(XlCall.xlfImsinh, inumber);

public static readonly int xlfImcosh = 594;
// 工作表函数, 计算复数的双曲余弦值
// object complexCosh = XlCall.Excel(XlCall.xlfImcosh, inumber);

public static readonly int xlfFilterxml = 595;
// 工作表函数, 使用指定的XPath从XML内容返回特定数据
// object filteredXml = XlCall.Excel(XlCall.xlfFilterxml, xml, xpath);

public static readonly int xlfWebservice = 596;
// 工作表函数, 从Web服务返回数据
// object webData = XlCall.Excel(XlCall.xlfWebservice, url);

public static readonly int xlfEncodeurl = 597;
// 工作表函数, 对URL进行编码
// object encodedUrl = XlCall.Excel(XlCall.xlfEncodeurl, text);

/* Excel command numbers */
public static readonly int xlcBeep = (0 | xlCommand);
// Excel命令, 发出蜂鸣声
// XlCall.Excel(XlCall.xlcBeep);

public static readonly int xlcOpen = (1 | xlCommand);
// Excel命令, 打开工作簿
// XlCall.Excel(XlCall.xlcOpen, fileName, updateLinks, readOnly, format, password, writeResPassword, ignoreReadOnlyRecommend, origin, delimiter, editable, notify, converter);

public static readonly int xlcOpenLinks = (2 | xlCommand);
// Excel命令, 打开链接的工作簿
// XlCall.Excel(XlCall.xlcOpenLinks, documentArray, readOnly, typeOfLink);

public static readonly int xlcCloseAll = (3 | xlCommand);
// Excel命令, 关闭所有工作簿
// XlCall.Excel(XlCall.xlcCloseAll, saveChanges);

public static readonly int xlcSave = (4 | xlCommand);
// Excel命令, 保存活动工作簿
// XlCall.Excel(XlCall.xlcSave);

public static readonly int xlcSaveAs = (5 | xlCommand);
// Excel命令, 另存为工作簿
// XlCall.Excel(XlCall.xlcSaveAs, fileName, fileFormat, password, writeResPassword, readOnlyRecommended, createBackup, addToMru, textCodepage, textVisualLayout, local);

public static readonly int xlcFileDelete = (6 | xlCommand);
// Excel命令, 删除文件
// XlCall.Excel(XlCall.xlcFileDelete, fileName);

public static readonly int xlcPageSetup = (7 | xlCommand);
// Excel命令, 页面设置
// XlCall.Excel(XlCall.xlcPageSetup, head, foot, left, right, top, bot, hding, grid, hCntr, vCntr, orient, paperSize, scale, pgNum, pOrder, bwCells, quality, headMarg, footMarg, notes, drafts);

public static readonly int xlcPrint = (8 | xlCommand);
// Excel命令, 打印
// XlCall.Excel(XlCall.xlcPrint, range, from, to, copies, preview, activePrinter, printToFile, collate, prToFileName);

public static readonly int xlcPrinterSetup = (9 | xlCommand);
// Excel命令, 打印机设置
// XlCall.Excel(XlCall.xlcPrinterSetup, printerText);

public static readonly int xlcQuit = (10 | xlCommand);
// Excel命令, 退出Excel
// XlCall.Excel(XlCall.xlcQuit);

public static readonly int xlcNewWindow = (11 | xlCommand);
// Excel命令, 新建窗口
// XlCall.Excel(XlCall.xlcNewWindow);

public static readonly int xlcArrangeAll = (12 | xlCommand);
// Excel命令, 重排窗口
// XlCall.Excel(XlCall.xlcArrangeAll, arrangeStyle, syncHorizontal, syncVertical, activeWorkbook);

public static readonly int xlcWindowSize = (13 | xlCommand);
// Excel命令, 调整窗口大小
// XlCall.Excel(XlCall.xlcWindowSize, width, height);

public static readonly int xlcWindowMove = (14 | xlCommand);
// Excel命令, 移动窗口
// XlCall.Excel(XlCall.xlcWindowMove, xPos, yPos);

public static readonly int xlcFull = (15 | xlCommand);
// Excel命令, 最大化窗口
// XlCall.Excel(XlCall.xlcFull);

public static readonly int xlcClose = (16 | xlCommand);
// Excel命令, 关闭窗口
// XlCall.Excel(XlCall.xlcClose, saveChanges);

public static readonly int xlcRun = (17 | xlCommand);
// Excel命令, 运行宏
// XlCall.Excel(XlCall.xlcRun, macro);

public static readonly int xlcSetPrintArea = (22 | xlCommand);
// Excel命令, 设置打印区域
// XlCall.Excel(XlCall.xlcSetPrintArea, rangeRef);

public static readonly int xlcSetPrintTitles = (23 | xlCommand);
// Excel命令, 设置打印标题
// XlCall.Excel(XlCall.xlcSetPrintTitles, titlesForRows, titlesForCols);

public static readonly int xlcSetPageBreak = (24 | xlCommand);
// Excel命令, 设置分页符
// XlCall.Excel(XlCall.xlcSetPageBreak, type, reference);

public static readonly int xlcRemovePageBreak = (25 | xlCommand);
// Excel命令, 删除分页符
// XlCall.Excel(XlCall.xlcRemovePageBreak, type, reference);

public static readonly int xlcFont = (26 | xlCommand);
// Excel命令, 设置字体
// XlCall.Excel(XlCall.xlcFont, nameText, sizeNum, bold, italic, underline, strike, color, outline, shadow);


public static readonly int xlcDisplay = (27 | xlCommand);
// Excel命令, 显示选项设置
// XlCall.Excel(XlCall.xlcDisplay, formulas, gridlines, headings, zeros, colorNum, reserved, outline, pageBreaks, objects, horizontal, vertical, sheetTabs);

public static readonly int xlcProtectDocument = (28 | xlCommand);
// Excel命令, 保护文档
// XlCall.Excel(XlCall.xlcProtectDocument, password, contents, window, objects, scenarios);

public static readonly int xlcPrecision = (29 | xlCommand);
// Excel命令, 设置计算精度
// XlCall.Excel(XlCall.xlcPrecision, asDisplayed);

public static readonly int xlcA1R1c1 = (30 | xlCommand);
// Excel命令, A1或R1C1引用样式切换
// XlCall.Excel(XlCall.xlcA1R1c1, a1Style);

public static readonly int xlcCalculateNow = (31 | xlCommand);
// Excel命令, 立即计算
// XlCall.Excel(XlCall.xlcCalculateNow);

public static readonly int xlcCalculation = (32 | xlCommand);
// Excel命令, 计算选项设置
// XlCall.Excel(XlCall.xlcCalculation, type, iter, maxIter, maxChange, updateRemote, precision, date1904, calcSave, saveValues);

public static readonly int xlcDataFind = (34 | xlCommand);
// Excel命令, 查找数据
// XlCall.Excel(XlCall.xlcDataFind, findWhat, lookBy, lookAt, lookIn, activeCell, matchCase, matchByte);

public static readonly int xlcExtract = (35 | xlCommand);
// Excel命令, 提取数据
// XlCall.Excel(XlCall.xlcExtract, unique);

public static readonly int xlcDataDelete = (36 | xlCommand);
// Excel命令, 删除数据
// XlCall.Excel(XlCall.xlcDataDelete);

public static readonly int xlcSetDatabase = (37 | xlCommand);
// Excel命令, 设置数据库区域
// XlCall.Excel(XlCall.xlcSetDatabase, rangeRef);

public static readonly int xlcSetCriteria = (38 | xlCommand);
// Excel命令, 设置条件区域
// XlCall.Excel(XlCall.xlcSetCriteria, rangeRef);

public static readonly int xlcSort = (39 | xlCommand);
// Excel命令, 排序
// XlCall.Excel(XlCall.xlcSort, sortBy, sortOrder, hasHeader, ignoreCase, sortBy2, sortOrder2, sortBy3, sortOrder3, orientation);

public static readonly int xlcDataSeries = (40 | xlCommand);
// Excel命令, 数据序列填充
// XlCall.Excel(XlCall.xlcDataSeries, rowcol, type, date, step, stop, trend);

public static readonly int xlcTable = (41 | xlCommand);
// Excel命令, 创建数据表
// XlCall.Excel(XlCall.xlcTable, rowInput, colInput);

public static readonly int xlcFormatNumber = (42 | xlCommand);
// Excel命令, 设置数字格式
// XlCall.Excel(XlCall.xlcFormatNumber, formatText);

public static readonly int xlcAlignment = (43 | xlCommand);
// Excel命令, 设置对齐方式
// XlCall.Excel(XlCall.xlcAlignment, horizontal, vertical, wrap, orientation, addIndent, shrink, mergeCells, readingOrder);

public static readonly int xlcStyle = (44 | xlCommand);
// Excel命令, 应用样式
// XlCall.Excel(XlCall.xlcStyle, styleText);

public static readonly int xlcBorder = (45 | xlCommand);
// Excel命令, 设置边框
// XlCall.Excel(XlCall.xlcBorder, outline, left, right, top, bottom, shade, color, lineStyle, weight);

public static readonly int xlcCellProtection = (46 | xlCommand);
// Excel命令, 设置单元格保护
// XlCall.Excel(XlCall.xlcCellProtection, locked, hidden);

public static readonly int xlcColumnWidth = (47 | xlCommand);
// Excel命令, 设置列宽
// XlCall.Excel(XlCall.xlcColumnWidth, width, reference, standardWidth, type);

public static readonly int xlcUndo = (48 | xlCommand);
// Excel命令, 撤销操作
// XlCall.Excel(XlCall.xlcUndo);

public static readonly int xlcCut = (49 | xlCommand);
// Excel命令, 剪切
// XlCall.Excel(XlCall.xlcCut, toReference);

public static readonly int xlcCopy = (50 | xlCommand);
// Excel命令, 复制
// XlCall.Excel(XlCall.xlcCopy, toReference);

public static readonly int xlcPaste = (51 | xlCommand);
// Excel命令, 粘贴
// XlCall.Excel(XlCall.xlcPaste);

public static readonly int xlcClear = (52 | xlCommand);
// Excel命令, 清除
// XlCall.Excel(XlCall.xlcClear, contents);

public static readonly int xlcPasteSpecial = (53 | xlCommand);
// Excel命令, 选择性粘贴
// XlCall.Excel(XlCall.xlcPasteSpecial, pasteWhat, operation, skipBlanks, transpose);

public static readonly int xlcEditDelete = (54 | xlCommand);
// Excel命令, 编辑删除
// XlCall.Excel(XlCall.xlcEditDelete, shiftCells);

public static readonly int xlcInsert = (55 | xlCommand);
// Excel命令, 插入
// XlCall.Excel(XlCall.xlcInsert, shiftCells);

public static readonly int xlcFillRight = (56 | xlCommand);
// Excel命令, 向右填充
// XlCall.Excel(XlCall.xlcFillRight);

public static readonly int xlcFillDown = (57 | xlCommand);
// Excel命令, 向下填充
// XlCall.Excel(XlCall.xlcFillDown);

public static readonly int xlcDefineName = (61 | xlCommand);
// Excel命令, 定义名称
// XlCall.Excel(XlCall.xlcDefineName, nameText, refersTo, macroType, shortcutText, hidden, category);

public static readonly int xlcCreateNames = (62 | xlCommand);
// Excel命令, 根据选定区域创建名称
// XlCall.Excel(XlCall.xlcCreateNames, top, left, bottom, right);

public static readonly int xlcFormulaGoto = (63 | xlCommand);
// Excel命令, 公式跳转
// XlCall.Excel(XlCall.xlcFormulaGoto, reference);

public static readonly int xlcFormulaFind = (64 | xlCommand);
// Excel命令, 查找公式
// XlCall.Excel(XlCall.xlcFormulaFind, findWhat, lookBy, lookAt, lookIn, activeCell, matchCase, matchByte);

public static readonly int xlcSelectLastCell = (65 | xlCommand);
// Excel命令, 选择最后一个单元格
// XlCall.Excel(XlCall.xlcSelectLastCell);

public static readonly int xlcShowActiveCell = (66 | xlCommand);
// Excel命令, 显示活动单元格
// XlCall.Excel(XlCall.xlcShowActiveCell);

public static readonly int xlcGalleryArea = (67 | xlCommand);
// Excel命令, 面积图库
// XlCall.Excel(XlCall.xlcGalleryArea, chartType);

public static readonly int xlcGalleryBar = (68 | xlCommand);
// Excel命令, 条形图库
// XlCall.Excel(XlCall.xlcGalleryBar, chartType);

public static readonly int xlcGalleryColumn = (69 | xlCommand);
// Excel命令, 柱形图库
// XlCall.Excel(XlCall.xlcGalleryColumn, chartType);

public static readonly int xlcGalleryLine = (70 | xlCommand);
// Excel命令, 折线图库
// XlCall.Excel(XlCall.xlcGalleryLine, chartType);

public static readonly int xlcGalleryPie = (71 | xlCommand);
// Excel命令, 饼图库
// XlCall.Excel(XlCall.xlcGalleryPie, chartType);

public static readonly int xlcGalleryScatter = (72 | xlCommand);
// Excel命令, 散点图库
// XlCall.Excel(XlCall.xlcGalleryScatter, chartType);

public static readonly int xlcCombination = (73 | xlCommand);
// Excel命令, 组合图
// XlCall.Excel(XlCall.xlcCombination, chartType);

public static readonly int xlcPreferred = (74 | xlCommand);
// Excel命令, 设为默认图表
// XlCall.Excel(XlCall.xlcPreferred);

public static readonly int xlcAddOverlay = (75 | xlCommand);
// Excel命令, 添加覆盖图
// XlCall.Excel(XlCall.xlcAddOverlay, chartType);

public static readonly int xlcGridlines = (76 | xlCommand);
// Excel命令, 显示/隐藏网格线
// XlCall.Excel(XlCall.xlcGridlines, majorX, majorY, minorX, minorY);

public static readonly int xlcSetPreferred = (77 | xlCommand);
// Excel命令, 设置默认图表类型
// XlCall.Excel(XlCall.xlcSetPreferred);

public static readonly int xlcAxes = (78 | xlCommand);
// Excel命令, 设置坐标轴
// XlCall.Excel(XlCall.xlcAxes, xAxis, yAxis);

public static readonly int xlcLegend = (79 | xlCommand);
// Excel命令, 设置图例
// XlCall.Excel(XlCall.xlcLegend, position);

public static readonly int xlcAttachText = (80 | xlCommand);
// Excel命令, 附加文本
// XlCall.Excel(XlCall.xlcAttachText, attachTo, seriesIndex, pointIndex);

public static readonly int xlcAddArrow = (81 | xlCommand);
// Excel命令, 添加箭头
// XlCall.Excel(XlCall.xlcAddArrow);

public static readonly int xlcSelectChart = (82 | xlCommand);
// Excel命令, 选择图表
// XlCall.Excel(XlCall.xlcSelectChart);

public static readonly int xlcSelectPlotArea = (83 | xlCommand);
// Excel命令, 选择绘图区
// XlCall.Excel(XlCall.xlcSelectPlotArea);

public static readonly int xlcPatterns = (84 | xlCommand);
// Excel命令, 设置图案
// XlCall.Excel(XlCall.xlcPatterns, areaPattern, areaForeColor, areaBackColor, borderPattern, borderForeColor, borderBackColor, borderStyle, borderWeight, shadow);

public static readonly int xlcMainChart = (85 | xlCommand);
// Excel命令, 设置主图表
// XlCall.Excel(XlCall.xlcMainChart, chartType, stack, varyByCategories, plotBy, dropLines, hiLoLines, seriesLines, upDownBars, hasRadarAxisLabels);

public static readonly int xlcOverlay = (86 | xlCommand);
// Excel命令, 设置覆盖图
// XlCall.Excel(XlCall.xlcOverlay, chartType, stack, varyByCategories, plotBy);

public static readonly int xlcScale = (87 | xlCommand);
// Excel命令, 设置坐标轴刻度
// XlCall.Excel(XlCall.xlcScale, axis, minimum, maximum, major, minor, cross, logarithmic, reverse, displayUnit, displayUnitLabel, baseUnit, majorUnit);

public static readonly int xlcFormatLegend = (88 | xlCommand);
// Excel命令, 设置图例格式
// XlCall.Excel(XlCall.xlcFormatLegend, position, top, left, width, height);

public static readonly int xlcFormatText = (89 | xlCommand);
// Excel命令, 设置文本格式
// XlCall.Excel(XlCall.xlcFormatText, attachTo, seriesIndex, pointIndex);

public static readonly int xlcEditRepeat = (90 | xlCommand);
// Excel命令, 重复编辑
// XlCall.Excel(XlCall.xlcEditRepeat);

public static readonly int xlcParse = (91 | xlCommand);
// Excel命令, 分列
// XlCall.Excel(XlCall.xlcParse, destination);

public static readonly int xlcJustify = (92 | xlCommand);
// Excel命令, 两端对齐
// XlCall.Excel(XlCall.xlcJustify);

public static readonly int xlcHide = (93 | xlCommand);
// Excel命令, 隐藏
// XlCall.Excel(XlCall.xlcHide, objectIDText);

public static readonly int xlcUnhide = (94 | xlCommand);
// Excel命令, 取消隐藏
// XlCall.Excel(XlCall.xlcUnhide, objectIDText);

public static readonly int xlcWorkspace = (95 | xlCommand);
// Excel命令, 工作区设置
// XlCall.Excel(XlCall.xlcWorkspace, fixedDecimal, numDecimals, r1c1Style, scrollBars, statusBar, formulaBar, noteIndicator, remoteRequests, moveAfterReturn, menuKeyAction, menuKey, dragDrop, alert, otherAlert, updateRemote, fillLabels, moveDirection, enterMove, cellDrag, borderColor, sheetTabs, infoWindow, showToolTips, largeButtons, editDirectly, autoComplete);

public static readonly int xlcFormula = (96 | xlCommand);
// Excel命令, 输入公式
// XlCall.Excel(XlCall.xlcFormula, formulaText);

public static readonly int xlcFormulaFill = (97 | xlCommand);
// Excel命令, 公式填充
// XlCall.Excel(XlCall.xlcFormulaFill, formulaText);

public static readonly int xlcFormulaArray = (98 | xlCommand);
// Excel命令, 输入数组公式
// XlCall.Excel(XlCall.xlcFormulaArray, formulaText);

public static readonly int xlcDataFindNext = (99 | xlCommand);
// Excel命令, 查找下一个
// XlCall.Excel(XlCall.xlcDataFindNext);

public static readonly int xlcDataFindPrev = (100 | xlCommand);
// Excel命令, 查找上一个
// XlCall.Excel(XlCall.xlcDataFindPrev);

public static readonly int xlcFormulaFindNext = (101 | xlCommand);
// Excel命令, 公式查找下一个
// XlCall.Excel(XlCall.xlcFormulaFindNext);

public static readonly int xlcFormulaFindPrev = (102 | xlCommand);
// Excel命令, 公式查找上一个
// XlCall.Excel(XlCall.xlcFormulaFindPrev);

public static readonly int xlcActivate = (103 | xlCommand);
// Excel命令, 激活
// XlCall.Excel(XlCall.xlcActivate, windowText, paneNum);

public static readonly int xlcActivateNext = (104 | xlCommand);
// Excel命令, 激活下一个窗口
// XlCall.Excel(XlCall.xlcActivateNext);

public static readonly int xlcActivatePrev = (105 | xlCommand);
// Excel命令, 激活上一个窗口
// XlCall.Excel(XlCall.xlcActivatePrev);

public static readonly int xlcUnlockedNext = (106 | xlCommand);
// Excel命令, 下一个未锁定的单元格
// XlCall.Excel(XlCall.xlcUnlockedNext);

public static readonly int xlcUnlockedPrev = (107 | xlCommand);
// Excel命令, 上一个未锁定的单元格
// XlCall.Excel(XlCall.xlcUnlockedPrev);

public static readonly int xlcCopyPicture = (108 | xlCommand);
// Excel命令, 复制图片
// XlCall.Excel(XlCall.xlcCopyPicture, appearance, format, size);

public static readonly int xlcSelect = (109 | xlCommand);
// Excel命令, 选择
// XlCall.Excel(XlCall.xlcSelect, reference, activeCell);

public static readonly int xlcDeleteName = (110 | xlCommand);
// Excel命令, 删除名称
// XlCall.Excel(XlCall.xlcDeleteName, nameText);

public static readonly int xlcDeleteFormat = (111 | xlCommand);
// Excel命令, 删除格式
// XlCall.Excel(XlCall.xlcDeleteFormat, formatText);

public static readonly int xlcVline = (112 | xlCommand);
// Excel命令, 垂直分界线
// XlCall.Excel(XlCall.xlcVline, paneNum);

public static readonly int xlcHline = (113 | xlCommand);
// Excel命令, 水平分界线
// XlCall.Excel(XlCall.xlcHline, paneNum);

public static readonly int xlcVpage = (114 | xlCommand);
// Excel命令, 垂直翻页
// XlCall.Excel(XlCall.xlcVpage, pages);

public static readonly int xlcHpage = (115 | xlCommand);
// Excel命令, 水平翻页
// XlCall.Excel(XlCall.xlcHpage, pages);

public static readonly int xlcVscroll = (116 | xlCommand);
// Excel命令, 垂直滚动
// XlCall.Excel(XlCall.xlcVscroll, position);

public static readonly int xlcHscroll = (117 | xlCommand);
// Excel命令, 水平滚动
// XlCall.Excel(XlCall.xlcHscroll, position);

public static readonly int xlcAlert = (118 | xlCommand);
// Excel命令, 显示警告
// XlCall.Excel(XlCall.xlcAlert, message, type, helpReference);

public static readonly int xlcNew = (119 | xlCommand);
// Excel命令, 新建工作簿
// XlCall.Excel(XlCall.xlcNew, typeNum);

public static readonly int xlcCancelCopy = (120 | xlCommand);
// Excel命令, 取消复制
// XlCall.Excel(XlCall.xlcCancelCopy);

public static readonly int xlcShowClipboard = (121 | xlCommand);
// Excel命令, 显示剪贴板
// XlCall.Excel(XlCall.xlcShowClipboard);

public static readonly int xlcMessage = (122 | xlCommand);
// Excel命令, 显示消息
// XlCall.Excel(XlCall.xlcMessage, message, type, modal);

public static readonly int xlcPasteLink = (124 | xlCommand);
// Excel命令, 粘贴链接
// XlCall.Excel(XlCall.xlcPasteLink);

public static readonly int xlcAppActivate = (125 | xlCommand);
// Excel命令, 激活应用程序
// XlCall.Excel(XlCall.xlcAppActivate, titleText, wait);

public static readonly int xlcDeleteArrow = (126 | xlCommand);
// Excel命令, 删除箭头
// XlCall.Excel(XlCall.xlcDeleteArrow);

public static readonly int xlcRowHeight = (127 | xlCommand);
// Excel命令, 设置行高
// XlCall.Excel(XlCall.xlcRowHeight, height, reference, standardHeight);

public static readonly int xlcFormatMove = (128 | xlCommand);
// Excel命令, 移动格式
// XlCall.Excel(XlCall.xlcFormatMove);

public static readonly int xlcFormatSize = (129 | xlCommand);
// Excel命令, 调整格式大小
// XlCall.Excel(XlCall.xlcFormatSize);

public static readonly int xlcFormulaReplace = (130 | xlCommand);
// Excel命令, 替换公式
// XlCall.Excel(XlCall.xlcFormulaReplace, findWhat, replaceWith, lookAt, lookBy, activeCell, matchCase, matchByte);

public static readonly int xlcSendKeys = (131 | xlCommand);
// Excel命令, 发送按键
// XlCall.Excel(XlCall.xlcSendKeys, keysText, wait);

public static readonly int xlcSelectSpecial = (132 | xlCommand);
// Excel命令, 定位条件
// XlCall.Excel(XlCall.xlcSelectSpecial, typeNum, valueType, levels);

public static readonly int xlcApplyNames = (133 | xlCommand);
// Excel命令, 应用名称
// XlCall.Excel(XlCall.xlcApplyNames, nameArray, ignoreRelativeAbsolute, useRowColumnNames, omitColumn, omitRow, orderColumnRow, appendLast);

public static readonly int xlcReplaceFont = (134 | xlCommand);
// Excel命令, 替换字体
// XlCall.Excel(XlCall.xlcReplaceFont, fontText, sizeNum, bold, italic, underline, strike, color, outline, shadow);

public static readonly int xlcFreezePanes = (135 | xlCommand);
// Excel命令, 冻结窗格
// XlCall.Excel(XlCall.xlcFreezePanes, freeze);

public static readonly int xlcShowInfo = (136 | xlCommand);
// Excel命令, 显示信息窗口
// XlCall.Excel(XlCall.xlcShowInfo);

public static readonly int xlcSplit = (137 | xlCommand);
// Excel命令, 拆分窗口
// XlCall.Excel(XlCall.xlcSplit, splitVertical, splitHorizontal);

public static readonly int xlcOnWindow = (138 | xlCommand);
// Excel命令, 窗口事件处理
// XlCall.Excel(XlCall.xlcOnWindow, windowText, macroText);

public static readonly int xlcOnData = (139 | xlCommand);
// Excel命令, 数据事件处理
// XlCall.Excel(XlCall.xlcOnData, channelText, macroText);

public static readonly int xlcDisableInput = (140 | xlCommand);
// Excel命令, 禁用输入
// XlCall.Excel(XlCall.xlcDisableInput, disable);

public static readonly int xlcEcho = (141 | xlCommand);
// Excel命令, 回显控制
// XlCall.Excel(XlCall.xlcEcho, status);

public static readonly int xlcOutline = (142 | xlCommand);
// Excel命令, 创建分级显示
// XlCall.Excel(XlCall.xlcOutline, autoStyles, direction, create);

public static readonly int xlcListNames = (143 | xlCommand);
// Excel命令, 列出名称
// XlCall.Excel(XlCall.xlcListNames);

public static readonly int xlcFileClose = (144 | xlCommand);
// Excel命令, 关闭文件
// XlCall.Excel(XlCall.xlcFileClose, saveChanges);

public static readonly int xlcSaveWorkbook = (145 | xlCommand);
// Excel命令, 保存工作簿
// XlCall.Excel(XlCall.xlcSaveWorkbook, promptForSummary, createBackup);

public static readonly int xlcDataForm = (146 | xlCommand);
// Excel命令, 显示数据表单
// XlCall.Excel(XlCall.xlcDataForm);

public static readonly int xlcCopyChart = (147 | xlCommand);
// Excel命令, 复制图表
// XlCall.Excel(XlCall.xlcCopyChart, size);

public static readonly int xlcOnTime = (148 | xlCommand);
// Excel命令, 定时执行
// XlCall.Excel(XlCall.xlcOnTime, earliestTime, macroText, latestTime, schedule);

public static readonly int xlcWait = (149 | xlCommand);
// Excel命令, 等待
// XlCall.Excel(XlCall.xlcWait, timeText);

public static readonly int xlcFormatFont = (150 | xlCommand);
// Excel命令, 设置字体格式
// XlCall.Excel(XlCall.xlcFormatFont, nameText, sizeNum, bold, italic, underline, strike, color, outline, shadow);

public static readonly int xlcFillUp = (151 | xlCommand);
// Excel命令, 向上填充
// XlCall.Excel(XlCall.xlcFillUp);

public static readonly int xlcFillLeft = (152 | xlCommand);
// Excel命令, 向左填充
// XlCall.Excel(XlCall.xlcFillLeft);

public static readonly int xlcDeleteOverlay = (153 | xlCommand);
// Excel命令, 删除覆盖图
// XlCall.Excel(XlCall.xlcDeleteOverlay);

public static readonly int xlcNote = (154 | xlCommand);
// Excel命令, 添加批注
// XlCall.Excel(XlCall.xlcNote, cellReference, text, startChar, numChars);

public static readonly int xlcShortMenus = (155 | xlCommand);
// Excel命令, 短菜单显示
// XlCall.Excel(XlCall.xlcShortMenus, shortMenus);

public static readonly int xlcSetUpdateStatus = (159 | xlCommand);
// Excel命令, 设置更新状态
// XlCall.Excel(XlCall.xlcSetUpdateStatus, linkText, status, typeOfLink);

public static readonly int xlcColorPalette = (161 | xlCommand);
// Excel命令, 调色板设置
// XlCall.Excel(XlCall.xlcColorPalette, colorNum, red, green, blue);

public static readonly int xlcDeleteStyle = (162 | xlCommand);
// Excel命令, 删除样式
// XlCall.Excel(XlCall.xlcDeleteStyle, styleText);

public static readonly int xlcWindowRestore = (163 | xlCommand);
// Excel命令, 恢复窗口
// XlCall.Excel(XlCall.xlcWindowRestore, windowText);

public static readonly int xlcWindowMaximize = (164 | xlCommand);
// Excel命令, 最大化窗口
// XlCall.Excel(XlCall.xlcWindowMaximize, windowText);

public static readonly int xlcError = (165 | xlCommand);
// Excel命令, 显示错误信息
// XlCall.Excel(XlCall.xlcError, enable, macroText);

public static readonly int xlcChangeLink = (166 | xlCommand);
// Excel命令, 更改链接
// XlCall.Excel(XlCall.xlcChangeLink, oldDocument, newDocument, typeOfLink);

public static readonly int xlcCalculateDocument = (167 | xlCommand);
// Excel命令, 计算文档
// XlCall.Excel(XlCall.xlcCalculateDocument);

public static readonly int xlcOnKey = (168 | xlCommand);
// Excel命令, 按键事件处理
// XlCall.Excel(XlCall.xlcOnKey, keyText, macroText);

public static readonly int xlcAppRestore = (169 | xlCommand);
// Excel命令, 恢复应用程序窗口
// XlCall.Excel(XlCall.xlcAppRestore, windowText);

public static readonly int xlcAppMove = (170 | xlCommand);
// Excel命令, 移动应用程序窗口
// XlCall.Excel(XlCall.xlcAppMove, xPos, yPos);

public static readonly int xlcAppSize = (171 | xlCommand);
// Excel命令, 调整应用程序窗口大小
// XlCall.Excel(XlCall.xlcAppSize, width, height);

public static readonly int xlcAppMinimize = (172 | xlCommand);
// Excel命令, 最小化应用程序窗口
// XlCall.Excel(XlCall.xlcAppMinimize, windowText);

public static readonly int xlcAppMaximize = (173 | xlCommand);
// Excel命令, 最大化应用程序窗口
// XlCall.Excel(XlCall.xlcAppMaximize, windowText);

public static readonly int xlcBringToFront = (174 | xlCommand);
// Excel命令, 置于顶层
// XlCall.Excel(XlCall.xlcBringToFront);

public static readonly int xlcSendToBack = (175 | xlCommand);
// Excel命令, 置于底层
// XlCall.Excel(XlCall.xlcSendToBack);

public static readonly int xlcMainChartType = (185 | xlCommand);
// Excel命令, 设置主图表类型
// XlCall.Excel(XlCall.xlcMainChartType, chartType);

public static readonly int xlcOverlayChartType = (186 | xlCommand);
// Excel命令, 设置覆盖图表类型
// XlCall.Excel(XlCall.xlcOverlayChartType, chartType);

public static readonly int xlcSelectEnd = (187 | xlCommand);
// Excel命令, 选择结束
// XlCall.Excel(XlCall.xlcSelectEnd, direction);

public static readonly int xlcOpenMail = (188 | xlCommand);
// Excel命令, 打开邮件
// XlCall.Excel(XlCall.xlcOpenMail, subject, to, cc, bcc, returnReceipt, importance, sensitivity);

public static readonly int xlcSendMail = (189 | xlCommand);
// Excel命令, 发送邮件
// XlCall.Excel(XlCall.xlcSendMail, to, cc, bcc, subject, returnReceipt, importance, sensitivity);

public static readonly int xlcStandardFont = (190 | xlCommand);
// Excel命令, 设置标准字体
// XlCall.Excel(XlCall.xlcStandardFont, nameText, sizeNum);

public static readonly int xlcConsolidate = (191 | xlCommand);
// Excel命令, 合并计算
// XlCall.Excel(XlCall.xlcConsolidate, sources, functionNum, topRow, leftCol, createLinks);

public static readonly int xlcSortSpecial = (192 | xlCommand);
// Excel命令, 特殊排序
// XlCall.Excel(XlCall.xlcSortSpecial, sortBy, sortOrder, hasHeader, ignoreCase, sortBy2, sortOrder2, sortBy3, sortOrder3, orientation, sortMethod);

public static readonly int xlcGallery3dArea = (193 | xlCommand);
// Excel命令, 3D面积图库
// XlCall.Excel(XlCall.xlcGallery3dArea, chartType);

public static readonly int xlcGallery3dColumn = (194 | xlCommand);
// Excel命令, 3D柱形图库
// XlCall.Excel(XlCall.xlcGallery3dColumn, chartType);

public static readonly int xlcGallery3dLine = (195 | xlCommand);
// Excel命令, 3D折线图库
// XlCall.Excel(XlCall.xlcGallery3dLine, chartType);

    public static readonly int xlcGallery3dPie = (196 | xlCommand);
// Excel命令, 3D饼图库
// XlCall.Excel(XlCall.xlcGallery3dPie, chartType);

public static readonly int xlcView3d = (197 | xlCommand);
// Excel命令, 3D视图
// XlCall.Excel(XlCall.xlcView3d, elevation, rotation);

public static readonly int xlcGoalSeek = (198 | xlCommand);
// Excel命令, 单变量求解
// XlCall.Excel(XlCall.xlcGoalSeek, targetCell, targetValue, changingCell);

public static readonly int xlcWorkgroup = (199 | xlCommand);
// Excel命令, 工作组
// XlCall.Excel(XlCall.xlcWorkgroup, array);

public static readonly int xlcFillGroup = (200 | xlCommand);
// Excel命令, 填充工作组
// XlCall.Excel(XlCall.xlcFillGroup);

public static readonly int xlcUpdateLink = (201 | xlCommand);
// Excel命令, 更新链接
// XlCall.Excel(XlCall.xlcUpdateLink, documentText, typeOfLink);

public static readonly int xlcPromote = (202 | xlCommand);
// Excel命令, 升级
// XlCall.Excel(XlCall.xlcPromote);

public static readonly int xlcDemote = (203 | xlCommand);
// Excel命令, 降级
// XlCall.Excel(XlCall.xlcDemote);

public static readonly int xlcShowDetail = (204 | xlCommand);
// Excel命令, 显示明细数据
// XlCall.Excel(XlCall.xlcShowDetail, expand, rowcol, rangeRef);

public static readonly int xlcUngroup = (206 | xlCommand);
// Excel命令, 取消组合
// XlCall.Excel(XlCall.xlcUngroup, rowcol);

public static readonly int xlcObjectProperties = (207 | xlCommand);
// Excel命令, 对象属性
// XlCall.Excel(XlCall.xlcObjectProperties, objectType, placement, printObject);

public static readonly int xlcSaveNewObject = (208 | xlCommand);
// Excel命令, 保存新对象
// XlCall.Excel(XlCall.xlcSaveNewObject, objectID);

public static readonly int xlcShare = (209 | xlCommand);
// Excel命令, 共享
// XlCall.Excel(XlCall.xlcShare, status, multiUserEditing, updateChanges, userName);

public static readonly int xlcShareName = (210 | xlCommand);
// Excel命令, 共享名称
// XlCall.Excel(XlCall.xlcShareName, oldNameText, newNameText, macroType);

public static readonly int xlcDuplicate = (211 | xlCommand);
// Excel命令, 复制对象
// XlCall.Excel(XlCall.xlcDuplicate);

public static readonly int xlcApplyStyle = (212 | xlCommand);
// Excel命令, 应用样式
// XlCall.Excel(XlCall.xlcApplyStyle, styleText);

public static readonly int xlcAssignToObject = (213 | xlCommand);
// Excel命令, 分配给对象
// XlCall.Excel(XlCall.xlcAssignToObject, macroText);

public static readonly int xlcObjectProtection = (214 | xlCommand);
// Excel命令, 对象保护
// XlCall.Excel(XlCall.xlcObjectProtection, locked, lockText);

public static readonly int xlcHideObject = (215 | xlCommand);
// Excel命令, 隐藏对象
// XlCall.Excel(XlCall.xlcHideObject, objectID, hide);

public static readonly int xlcSetExtract = (216 | xlCommand);
// Excel命令, 设置提取区域
// XlCall.Excel(XlCall.xlcSetExtract, rangeRef);

public static readonly int xlcCreatePublisher = (217 | xlCommand);
// Excel命令, 创建发布者
// XlCall.Excel(XlCall.xlcCreatePublisher, fileName, appearance, size, format);

public static readonly int xlcSubscribeTo = (218 | xlCommand);
// Excel命令, 订阅
// XlCall.Excel(XlCall.xlcSubscribeTo, fileName, format);

    public static readonly int xlcAttributes = (219 | xlCommand);
// Excel命令, 属性设置
// XlCall.Excel(XlCall.xlcAttributes, cellRef, bold, italic, underline, strike, color, outline, shadow);

public static readonly int xlcShowToolbar = (220 | xlCommand);
// Excel命令, 显示工具栏
// XlCall.Excel(XlCall.xlcShowToolbar, barID, show);

public static readonly int xlcPrintPreview = (222 | xlCommand);
// Excel命令, 打印预览
// XlCall.Excel(XlCall.xlcPrintPreview);

public static readonly int xlcEditColor = (223 | xlCommand);
// Excel命令, 编辑颜色
// XlCall.Excel(XlCall.xlcEditColor, colorNum, red, green, blue);

public static readonly int xlcShowLevels = (224 | xlCommand);
// Excel命令, 显示级别
// XlCall.Excel(XlCall.xlcShowLevels, rowLevels, colLevels);

public static readonly int xlcFormatMain = (225 | xlCommand);
// Excel命令, 设置主图表格式
// XlCall.Excel(XlCall.xlcFormatMain);

public static readonly int xlcFormatOverlay = (226 | xlCommand);
// Excel命令, 设置覆盖图表格式
// XlCall.Excel(XlCall.xlcFormatOverlay);

public static readonly int xlcOnRecalc = (227 | xlCommand);
// Excel命令, 重新计算事件处理
// XlCall.Excel(XlCall.xlcOnRecalc, macroText);

public static readonly int xlcEditSeries = (228 | xlCommand);
// Excel命令, 编辑系列
// XlCall.Excel(XlCall.xlcEditSeries, series, name, xValues, yValues, zValues, plotOrder);

public static readonly int xlcDefineStyle = (229 | xlCommand);
// Excel命令, 定义样式
// XlCall.Excel(XlCall.xlcDefineStyle, styleText);

public static readonly int xlcLinePrint = (240 | xlCommand);
// Excel命令, 行打印设置
// XlCall.Excel(XlCall.xlcLinePrint, startLine, endLine, pageEnd);

public static readonly int xlcEnterData = (243 | xlCommand);
// Excel命令, 输入数据
// XlCall.Excel(XlCall.xlcEnterData, idNum, data);

public static readonly int xlcGalleryRadar = (249 | xlCommand);
// Excel命令, 雷达图库
// XlCall.Excel(XlCall.xlcGalleryRadar, chartType);

public static readonly int xlcMergeStyles = (250 | xlCommand);
// Excel命令, 合并样式
// XlCall.Excel(XlCall.xlcMergeStyles, fromDocument);

public static readonly int xlcEditionOptions = (251 | xlCommand);
// Excel命令, 版本选项
// XlCall.Excel(XlCall.xlcEditionOptions, type, name, reference, format, size, appearance);

public static readonly int xlcPastePicture = (252 | xlCommand);
// Excel命令, 粘贴图片
// XlCall.Excel(XlCall.xlcPastePicture);

public static readonly int xlcPastePictureLink = (253 | xlCommand);
// Excel命令, 粘贴图片链接
// XlCall.Excel(XlCall.xlcPastePictureLink);

public static readonly int xlcSpelling = (254 | xlCommand);
// Excel命令, 拼写检查
// XlCall.Excel(XlCall.xlcSpelling, customDict, ignoreUppercase, alwaysSuggest, suggestFromMainDict, ignoreMixedDigits, language);

public static readonly int xlcZoom = (256 | xlCommand);
// Excel命令, 缩放
// XlCall.Excel(XlCall.xlcZoom, magnification);

public static readonly int xlcResume = (258 | xlCommand);
// Excel命令, 恢复
// XlCall.Excel(XlCall.xlcResume);

public static readonly int xlcInsertObject = (259 | xlCommand);
// Excel命令, 插入对象
// XlCall.Excel(XlCall.xlcInsertObject, objectClass, fileName, linkToFile, displayAsIcon, iconFileName, iconIndex, iconLabel);

    public static readonly int xlcWindowMinimize = (260 | xlCommand);
// Excel命令, 最小化窗口
// XlCall.Excel(XlCall.xlcWindowMinimize, windowText);

public static readonly int xlcSize = (261 | xlCommand);
// Excel命令, 调整大小
// XlCall.Excel(XlCall.xlcSize, width, height);

public static readonly int xlcMove = (262 | xlCommand);
// Excel命令, 移动
// XlCall.Excel(XlCall.xlcMove, xPos, yPos);

public static readonly int xlcSoundNote = (265 | xlCommand);
// Excel命令, 声音批注
// XlCall.Excel(XlCall.xlcSoundNote, cellReference, fileText, resource);

public static readonly int xlcSoundPlay = (266 | xlCommand);
// Excel命令, 播放声音
// XlCall.Excel(XlCall.xlcSoundPlay, cellReference);

public static readonly int xlcFormatShape = (267 | xlCommand);
// Excel命令, 设置形状格式
// XlCall.Excel(XlCall.xlcFormatShape, fillPattern, fillForeColor, fillBackColor, linePattern, lineForeColor, lineBackColor, lineStyle, lineWeight, arrowHeadLength, arrowHeadWidth, arrowHeadStyle, shadow, roundCorners);

public static readonly int xlcExtendPolygon = (268 | xlCommand);
// Excel命令, 扩展多边形
// XlCall.Excel(XlCall.xlcExtendPolygon, array);

public static readonly int xlcFormatAuto = (269 | xlCommand);
// Excel命令, 自动套用格式
// XlCall.Excel(XlCall.xlcFormatAuto, formatNum, number, font, alignment, border, pattern, width);

public static readonly int xlcGallery3dBar = (272 | xlCommand);
// Excel命令, 3D条形图库
// XlCall.Excel(XlCall.xlcGallery3dBar, chartType);

public static readonly int xlcGallery3dSurface = (273 | xlCommand);
// Excel命令, 3D曲面图库
// XlCall.Excel(XlCall.xlcGallery3dSurface, chartType);

public static readonly int xlcFillAuto = (274 | xlCommand);
// Excel命令, 自动填充
// XlCall.Excel(XlCall.xlcFillAuto, rangeRef);

public static readonly int xlcCustomizeToolbar = (276 | xlCommand);
// Excel命令, 自定义工具栏
// XlCall.Excel(XlCall.xlcCustomizeToolbar, barID);

public static readonly int xlcAddTool = (277 | xlCommand);
// Excel命令, 添加工具
// XlCall.Excel(XlCall.xlcAddTool, barID, position, toolRef);

public static readonly int xlcEditObject = (278 | xlCommand);
// Excel命令, 编辑对象
// XlCall.Excel(XlCall.xlcEditObject, verb);

public static readonly int xlcOnDoubleclick = (279 | xlCommand);
// Excel命令, 双击事件处理
// XlCall.Excel(XlCall.xlcOnDoubleclick, macroText);

public static readonly int xlcOnEntry = (280 | xlCommand);
// Excel命令, 输入事件处理
// XlCall.Excel(XlCall.xlcOnEntry, macroText);

public static readonly int xlcWorkbookAdd = (281 | xlCommand);
// Excel命令, 添加工作簿
// XlCall.Excel(XlCall.xlcWorkbookAdd, array);

public static readonly int xlcWorkbookMove = (282 | xlCommand);
// Excel命令, 移动工作簿
// XlCall.Excel(XlCall.xlcWorkbookMove, position);

public static readonly int xlcWorkbookCopy = (283 | xlCommand);
// Excel命令, 复制工作簿
// XlCall.Excel(XlCall.xlcWorkbookCopy, position);

public static readonly int xlcWorkbookOptions = (284 | xlCommand);
// Excel命令, 工作簿选项
// XlCall.Excel(XlCall.xlcWorkbookOptions, array);

public static readonly int xlcSaveWorkspace = (285 | xlCommand);
// Excel命令, 保存工作区
// XlCall.Excel(XlCall.xlcSaveWorkspace, fileName);

public static readonly int xlcChartWizard = (288 | xlCommand);
// Excel命令, 图表向导
// XlCall.Excel(XlCall.xlcChartWizard, gallery, typeNum, plotBy, categories, seriesLabels, hasLegend, title, xTitle, yTitle, zTitle);

public static readonly int xlcDeleteTool = (289 | xlCommand);
// Excel命令, 删除工具
// XlCall.Excel(XlCall.xlcDeleteTool, barID, position);

public static readonly int xlcMoveTool = (290 | xlCommand);
// Excel命令, 移动工具
// XlCall.Excel(XlCall.xlcMoveTool, barID, oldPosition, newPosition);

public static readonly int xlcWorkbookSelect = (291 | xlCommand);
// Excel命令, 选择工作簿
// XlCall.Excel(XlCall.xlcWorkbookSelect, items, group);

public static readonly int xlcWorkbookActivate = (292 | xlCommand);
// Excel命令, 激活工作簿
// XlCall.Excel(XlCall.xlcWorkbookActivate, sheetName);

public static readonly int xlcAssignToTool = (293 | xlCommand);
// Excel命令, 分配给工具
// XlCall.Excel(XlCall.xlcAssignToTool, barID, position, macroRef);

public static readonly int xlcCopyTool = (295 | xlCommand);
// Excel命令, 复制工具
// XlCall.Excel(XlCall.xlcCopyTool, barID, oldPosition, newPosition);

public static readonly int xlcResetTool = (296 | xlCommand);
// Excel命令, 重置工具
// XlCall.Excel(XlCall.xlcResetTool, barID);

public static readonly int xlcConstrainNumeric = (297 | xlCommand);
// Excel命令, 限制为数字
// XlCall.Excel(XlCall.xlcConstrainNumeric, constrain);

public static readonly int xlcPasteTool = (298 | xlCommand);
// Excel命令, 粘贴工具
// XlCall.Excel(XlCall.xlcPasteTool, barID, position);

public static readonly int xlcPlacement = (300 | xlCommand);
// Excel命令, 放置
// XlCall.Excel(XlCall.xlcPlacement, placement);

public static readonly int xlcFillWorkgroup = (301 | xlCommand);
// Excel命令, 填充工作组
// XlCall.Excel(XlCall.xlcFillWorkgroup);

public static readonly int xlcWorkbookNew = (302 | xlCommand);
// Excel命令, 新建工作簿
// XlCall.Excel(XlCall.xlcWorkbookNew, array);

public static readonly int xlcScenarioCells = (305 | xlCommand);
// Excel命令, 方案单元格
// XlCall.Excel(XlCall.xlcScenarioCells, changingCells);

public static readonly int xlcScenarioDelete = (306 | xlCommand);
// Excel命令, 删除方案
// XlCall.Excel(XlCall.xlcScenarioDelete, scenarioName);

public static readonly int xlcScenarioAdd = (307 | xlCommand);
// Excel命令, 添加方案
// XlCall.Excel(XlCall.xlcScenarioAdd, scenarioName, changingCells, values, comment, hidden, preventChanges);

public static readonly int xlcScenarioEdit = (308 | xlCommand);
// Excel命令, 编辑方案
// XlCall.Excel(XlCall.xlcScenarioEdit, scenarioName, changingCells, values, comment, hidden, preventChanges);

public static readonly int xlcScenarioShow = (309 | xlCommand);
// Excel命令, 显示方案
// XlCall.Excel(XlCall.xlcScenarioShow, scenarioName);

public static readonly int xlcScenarioShowNext = (310 | xlCommand);
// Excel命令, 显示下一个方案
// XlCall.Excel(XlCall.xlcScenarioShowNext);

public static readonly int xlcScenarioSummary = (311 | xlCommand);
// Excel命令, 方案摘要
// XlCall.Excel(XlCall.xlcScenarioSummary, resultCells, reportType);

public static readonly int xlcPivotTableWizard = (312 | xlCommand);
// Excel命令, 数据透视表向导
// XlCall.Excel(XlCall.xlcPivotTableWizard, sourceType, sourceData, tableDestination, tableName, rowGrand, colGrand, saveData, autoFormat, pageFieldOrder, nullString, create);

public static readonly int xlcPivotFieldProperties = (313 | xlCommand);
// Excel命令, 数据透视表字段属性
// XlCall.Excel(XlCall.xlcPivotFieldProperties, field, orientation, function, subtotals, pageBreak, outline, insertBlankRow, showItems, insertPageBreak, dragToRow, dragToColumn, dragToPage, dragToData, multipleItems);

public static readonly int xlcPivotField = (314 | xlCommand);
// Excel命令, 数据透视表字段
// XlCall.Excel(XlCall.xlcPivotField, field, orientation);

public static readonly int xlcPivotItem = (315 | xlCommand);
// Excel命令, 数据透视表项
// XlCall.Excel(XlCall.xlcPivotItem, field, item, show);

public static readonly int xlcPivotAddFields = (316 | xlCommand);
// Excel命令, 添加数据透视表字段
// XlCall.Excel(XlCall.xlcPivotAddFields, rowFields, columnFields, pageFields, addToTable);

public static readonly int xlcOptionsCalculation = (318 | xlCommand);
// Excel命令, 计算选项
// XlCall.Excel(XlCall.xlcOptionsCalculation, type, iter, maxIter, maxChange, updateRemote, precision, date1904, calcSave, saveValues);

public static readonly int xlcOptionsEdit = (319 | xlCommand);
// Excel命令, 编辑选项
// XlCall.Excel(XlCall.xlcOptionsEdit, editDirectly, moveAfterReturn, fixedDecimal, numDecimals, cursorMovement, copyObjectsWithCells, askToUpdateLinks, animateInsertionAndDeletion, moveSelection, alertBeforeOverwriting, enableAutoComplete);

public static readonly int xlcOptionsView = (320 | xlCommand);
// Excel命令, 视图选项
// XlCall.Excel(XlCall.xlcOptionsView, showFormulaBar, showStatusBar, showNoteIndicator, showObjects, showHorizontalScrollBar, showVerticalScrollBar, showSheetTabs, pageBreaks, formulas, gridlines, color, headings, outlineSymbols, zeroValues, sheetTabs);

public static readonly int xlcAddinManager = (321 | xlCommand);
// Excel命令, 加载项管理器
// XlCall.Excel(XlCall.xlcAddinManager);

public static readonly int xlcMenuEditor = (322 | xlCommand);
// Excel命令, 菜单编辑器
// XlCall.Excel(XlCall.xlcMenuEditor);

public static readonly int xlcAttachToolbars = (323 | xlCommand);
// Excel命令, 附加工具栏
// XlCall.Excel(XlCall.xlcAttachToolbars);

public static readonly int xlcVbaactivate = (324 | xlCommand);
// Excel命令, 激活VBA
// XlCall.Excel(XlCall.xlcVbaactivate);

public static readonly int xlcOptionsChart = (325 | xlCommand);
// Excel命令, 图表选项
// XlCall.Excel(XlCall.xlcOptionsChart, emptyCellsPlotted, plotVisibleCells, chartSize);

public static readonly int xlcVbaInsertFile = (328 | xlCommand);
// Excel命令, VBA插入文件
// XlCall.Excel(XlCall.xlcVbaInsertFile, fileName);

public static readonly int xlcVbaProcedureDefinition = (330 | xlCommand);
// Excel命令, VBA过程定义
// XlCall.Excel(XlCall.xlcVbaProcedureDefinition, procedure);

public static readonly int xlcRoutingSlip = (336 | xlCommand);
// Excel命令, 传递名单
// XlCall.Excel(XlCall.xlcRoutingSlip, recipients, subject, message, returnWhenDone, trackStatus, protect);

public static readonly int xlcRouteDocument = (338 | xlCommand);
// Excel命令, 传递文档
// XlCall.Excel(XlCall.xlcRouteDocument);

public static readonly int xlcMailLogon = (339 | xlCommand);
// Excel命令, 邮件登录
// XlCall.Excel(XlCall.xlcMailLogon, name, password, downloadNewMail);

public static readonly int xlcInsertPicture = (342 | xlCommand);
// Excel命令, 插入图片
// XlCall.Excel(XlCall.xlcInsertPicture, fileName, filterNumber, linkToFile, saveWithDocument);

public static readonly int xlcEditTool = (343 | xlCommand);
// Excel命令, 编辑工具
// XlCall.Excel(XlCall.xlcEditTool, barID, position, macroRef);

public static readonly int xlcGalleryDoughnut = (344 | xlCommand);
// Excel命令, 圆环图库
// XlCall.Excel(XlCall.xlcGalleryDoughnut, chartType);

public static readonly int xlcChartTrend = (350 | xlCommand);
// Excel命令, 图表趋势线
// XlCall.Excel(XlCall.xlcChartTrend, type, order, period, forward, backward, intercept, displayEquation, displayRSquared, name);

public static readonly int xlcPivotItemProperties = (352 | xlCommand);
// Excel命令, 数据透视表项属性
// XlCall.Excel(XlCall.xlcPivotItemProperties, field, item, name, formula, numberFormat, hidden, parent);

public static readonly int xlcWorkbookInsert = (354 | xlCommand);
// Excel命令, 插入工作簿
// XlCall.Excel(XlCall.xlcWorkbookInsert, type);

public static readonly int xlcOptionsTransition = (355 | xlCommand);
// Excel命令, 转换选项
// XlCall.Excel(XlCall.xlcOptionsTransition, navigationKeys, menuKey, otherHelp, formulaEntry, formulaEvaluation, sheetOptions);

public static readonly int xlcOptionsGeneral = (356 | xlCommand);
// Excel命令, 常规选项
// XlCall.Excel(XlCall.xlcOptionsGeneral, referenceStyle, ignoreRemoteRequests, recentlyUsedFileList, sheetsInNewWorkbook, standardFont, standardFontSize, defaultFilePath, alternateStartupFilePath, userName, promptForSummaryInfo, showTipOfDay);

public static readonly int xlcFilterAdvanced = (370 | xlCommand);
// Excel命令, 高级筛选
// XlCall.Excel(XlCall.xlcFilterAdvanced, action, criteriaRange, copyToRange, unique);

public static readonly int xlcMailAddMailer = (373 | xlCommand);
// Excel命令, 添加邮件程序
// XlCall.Excel(XlCall.xlcMailAddMailer);

public static readonly int xlcMailDeleteMailer = (374 | xlCommand);
// Excel命令, 删除邮件程序
// XlCall.Excel(XlCall.xlcMailDeleteMailer);

public static readonly int xlcMailReply = (375 | xlCommand);
// Excel命令, 邮件回复
// XlCall.Excel(XlCall.xlcMailReply);

public static readonly int xlcMailReplyAll = (376 | xlCommand);
// Excel命令, 邮件全部回复
// XlCall.Excel(XlCall.xlcMailReplyAll);

public static readonly int xlcMailForward = (377 | xlCommand);
// Excel命令, 邮件转发
// XlCall.Excel(XlCall.xlcMailForward);

public static readonly int xlcMailNextLetter = (378 | xlCommand);
// Excel命令, 下一封邮件
// XlCall.Excel(XlCall.xlcMailNextLetter);

public static readonly int xlcDataLabel = (379 | xlCommand);
// Excel命令, 数据标签
// XlCall.Excel(XlCall.xlcDataLabel, showLabel, showPercent, showBubbleSize, separator);

public static readonly int xlcInsertTitle = (380 | xlCommand);
// Excel命令, 插入标题
// XlCall.Excel(XlCall.xlcInsertTitle);

public static readonly int xlcFontProperties = (381 | xlCommand);
// Excel命令, 字体属性
// XlCall.Excel(XlCall.xlcFontProperties, nameText, sizeNum, bold, italic, underline, strike, color, outline, shadow);

public static readonly int xlcMacroOptions = (382 | xlCommand);
// Excel命令, 宏选项
// XlCall.Excel(XlCall.xlcMacroOptions, macro, description, shortcutKey, functionCategory, statusBarText, helpContextID, helpFile);

public static readonly int xlcWorkbookHide = (383 | xlCommand);
// Excel命令, 隐藏工作簿
// XlCall.Excel(XlCall.xlcWorkbookHide, sheetName, veryHidden);

public static readonly int xlcWorkbookUnhide = (384 | xlCommand);
// Excel命令, 取消隐藏工作簿
// XlCall.Excel(XlCall.xlcWorkbookUnhide, sheetName);

public static readonly int xlcWorkbookDelete = (385 | xlCommand);
// Excel命令, 删除工作簿
// XlCall.Excel(XlCall.xlcWorkbookDelete, sheetName);

public static readonly int xlcWorkbookName = (386 | xlCommand);
// Excel命令, 工作簿名称
// XlCall.Excel(XlCall.xlcWorkbookName, sheetName, newName);

public static readonly int xlcGalleryCustom = (388 | xlCommand);
// Excel命令, 自定义图库
// XlCall.Excel(XlCall.xlcGalleryCustom, chartType);

public static readonly int xlcAddChartAutoformat = (390 | xlCommand);
// Excel命令, 添加图表自动格式
// XlCall.Excel(XlCall.xlcAddChartAutoformat, formatName);

public static readonly int xlcDeleteChartAutoformat = (391 | xlCommand);
// Excel命令, 删除图表自动格式
// XlCall.Excel(XlCall.xlcDeleteChartAutoformat, formatName);

public static readonly int xlcChartAddData = (392 | xlCommand);
// Excel命令, 添加图表数据
// XlCall.Excel(XlCall.xlcChartAddData, rangeRef, rowcol, seriesLabels, categories, replace);

public static readonly int xlcAutoOutline = (393 | xlCommand);
// Excel命令, 自动创建分级显示
// XlCall.Excel(XlCall.xlcAutoOutline);

public static readonly int xlcTabOrder = (394 | xlCommand);
// Excel命令, Tab键顺序
// XlCall.Excel(XlCall.xlcTabOrder, order);

public static readonly int xlcShowDialog = (395 | xlCommand);
// Excel命令, 显示对话框
// XlCall.Excel(XlCall.xlcShowDialog, dialogID);

public static readonly int xlcSelectAll = (396 | xlCommand);
// Excel命令, 全选
// XlCall.Excel(XlCall.xlcSelectAll);

public static readonly int xlcUngroupSheets = (397 | xlCommand);
// Excel命令, 取消工作表组合
// XlCall.Excel(XlCall.xlcUngroupSheets);

public static readonly int xlcSubtotalCreate = (398 | xlCommand);
// Excel命令, 创建分类汇总
// XlCall.Excel(XlCall.xlcSubtotalCreate, atEachChange, function, totalList, replace, pageBreaks, summaryBelowData);

public static readonly int xlcSubtotalRemove = (399 | xlCommand);
// Excel命令, 删除分类汇总
// XlCall.Excel(XlCall.xlcSubtotalRemove);

public static readonly int xlcRenameObject = (400 | xlCommand);
// Excel命令, 重命名对象
// XlCall.Excel(XlCall.xlcRenameObject, oldName, newName);

public static readonly int xlcWorkbookScroll = (412 | xlCommand);
// Excel命令, 工作簿滚动
// XlCall.Excel(XlCall.xlcWorkbookScroll, vertical, horizontal);

public static readonly int xlcWorkbookNext = (413 | xlCommand);
// Excel命令, 下一个工作簿
// XlCall.Excel(XlCall.xlcWorkbookNext);

public static readonly int xlcWorkbookPrev = (414 | xlCommand);
// Excel命令, 上一个工作簿
// XlCall.Excel(XlCall.xlcWorkbookPrev);

public static readonly int xlcWorkbookTabSplit = (415 | xlCommand);
// Excel命令, 工作簿标签拆分
// XlCall.Excel(XlCall.xlcWorkbookTabSplit, position);

public static readonly int xlcFullScreen = (416 | xlCommand);
// Excel命令, 全屏显示
// XlCall.Excel(XlCall.xlcFullScreen);

public static readonly int xlcWorkbookProtect = (417 | xlCommand);
// Excel命令, 保护工作簿
// XlCall.Excel(XlCall.xlcWorkbookProtect, password, structure, windows);

public static readonly int xlcScrollbarProperties = (420 | xlCommand);
// Excel命令, 滚动条属性
// XlCall.Excel(XlCall.xlcScrollbarProperties, min, max, step, page, value, link);

public static readonly int xlcPivotShowPages = (421 | xlCommand);
// Excel命令, 数据透视表显示页面
// XlCall.Excel(XlCall.xlcPivotShowPages, pageField);

public static readonly int xlcTextToColumns = (422 | xlCommand);
// Excel命令, 文本分列
// XlCall.Excel(XlCall.xlcTextToColumns, destination, dataType, textQualifier, consecutiveDelimiters, tab, semicolon, comma, space, other, otherChar, fieldInfo);

public static readonly int xlcFormatCharttype = (423 | xlCommand);
// Excel命令, 设置图表类型格式
// XlCall.Excel(XlCall.xlcFormatCharttype, chartType, applyTo);

public static readonly int xlcLinkFormat = (424 | xlCommand);
// Excel命令, 链接格式
// XlCall.Excel(XlCall.xlcLinkFormat, updateMethod);

public static readonly int xlcTracerDisplay = (425 | xlCommand);
// Excel命令, 显示追踪器
// XlCall.Excel(XlCall.xlcTracerDisplay);

public static readonly int xlcTracerNavigate = (430 | xlCommand);
// Excel命令, 导航追踪器
// XlCall.Excel(XlCall.xlcTracerNavigate, navigateTo, corner);

public static readonly int xlcTracerClear = (431 | xlCommand);
// Excel命令, 清除追踪器
// XlCall.Excel(XlCall.xlcTracerClear, whatToClear);

public static readonly int xlcTracerError = (432 | xlCommand);
// Excel命令, 错误追踪器
// XlCall.Excel(XlCall.xlcTracerError);

public static readonly int xlcPivotFieldGroup = (433 | xlCommand);
// Excel命令, 数据透视表字段分组
// XlCall.Excel(XlCall.xlcPivotFieldGroup, start, end, by, periods);

public static readonly int xlcPivotFieldUngroup = (434 | xlCommand);
// Excel命令, 数据透视表字段取消分组
// XlCall.Excel(XlCall.xlcPivotFieldUngroup);

public static readonly int xlcCheckboxProperties = (435 | xlCommand);
// Excel命令, 复选框属性
// XlCall.Excel(XlCall.xlcCheckboxProperties, value, link);

public static readonly int xlcLabelProperties = (436 | xlCommand);
// Excel命令, 标签属性
// XlCall.Excel(XlCall.xlcLabelProperties, text, link);

public static readonly int xlcListboxProperties = (437 | xlCommand);
// Excel命令, 列表框属性
// XlCall.Excel(XlCall.xlcListboxProperties, inputRange, link, selectedIndex, multiSelect);

public static readonly int xlcEditboxProperties = (438 | xlCommand);
// Excel命令, 编辑框属性
// XlCall.Excel(XlCall.xlcEditboxProperties, text, link, multiLine, verticalScroll, horizontalScroll);

public static readonly int xlcPivotRefresh = (439 | xlCommand);
// Excel命令, 刷新数据透视表
// XlCall.Excel(XlCall.xlcPivotRefresh);

public static readonly int xlcLinkCombo = (440 | xlCommand);
// Excel命令, 链接组合框
// XlCall.Excel(XlCall.xlcLinkCombo);

public static readonly int xlcOpenText = (441 | xlCommand);
// Excel命令, 打开文本文件
// XlCall.Excel(XlCall.xlcOpenText, fileName, origin, startRow, dataType, textQualifier, consecutiveDelimiters, tab, semicolon, comma, space, other, otherChar, fieldInfo);

public static readonly int xlcHideDialog = (442 | xlCommand);
// Excel命令, 隐藏对话框
// XlCall.Excel(XlCall.xlcHideDialog, dialogID);

public static readonly int xlcSetDialogFocus = (443 | xlCommand);
// Excel命令, 设置对话框焦点
// XlCall.Excel(XlCall.xlcSetDialogFocus, itemText);

public static readonly int xlcEnableObject = (444 | xlCommand);
// Excel命令, 启用对象
// XlCall.Excel(XlCall.xlcEnableObject, objectID, enable);

public static readonly int xlcPushbuttonProperties = (445 | xlCommand);
// Excel命令, 按钮属性
// XlCall.Excel(XlCall.xlcPushbuttonProperties, text, link);

public static readonly int xlcSetDialogDefault = (446 | xlCommand);
// Excel命令, 设置对话框默认值
// XlCall.Excel(XlCall.xlcSetDialogDefault, itemText);

public static readonly int xlcFilter = (447 | xlCommand);
// Excel命令, 筛选
// XlCall.Excel(XlCall.xlcFilter, field, criteria1, operator, criteria2);

public static readonly int xlcFilterShowAll = (448 | xlCommand);
// Excel命令, 显示全部筛选
// XlCall.Excel(XlCall.xlcFilterShowAll);

public static readonly int xlcClearOutline = (449 | xlCommand);
// Excel命令, 清除分级显示
// XlCall.Excel(XlCall.xlcClearOutline);

public static readonly int xlcFunctionWizard = (450 | xlCommand);
// Excel命令, 函数向导
// XlCall.Excel(XlCall.xlcFunctionWizard);

public static readonly int xlcAddListItem = (451 | xlCommand);
// Excel命令, 添加列表项
// XlCall.Excel(XlCall.xlcAddListItem, itemText);

public static readonly int xlcSetListItem = (452 | xlCommand);
// Excel命令, 设置列表项
// XlCall.Excel(XlCall.xlcSetListItem, itemText);

public static readonly int xlcRemoveListItem = (453 | xlCommand);
// Excel命令, 移除列表项
// XlCall.Excel(XlCall.xlcRemoveListItem, itemText);

public static readonly int xlcSelectListItem = (454 | xlCommand);
// Excel命令, 选择列表项
// XlCall.Excel(XlCall.xlcSelectListItem, itemText);

public static readonly int xlcSetControlValue = (455 | xlCommand);
// Excel命令, 设置控件值
// XlCall.Excel(XlCall.xlcSetControlValue, value);

public static readonly int xlcSaveCopyAs = (456 | xlCommand);
// Excel命令, 另存副本
// XlCall.Excel(XlCall.xlcSaveCopyAs, fileName);

public static readonly int xlcOptionsListsAdd = (458 | xlCommand);
// Excel命令, 添加选项列表
// XlCall.Excel(XlCall.xlcOptionsListsAdd, listName, listArray);

public static readonly int xlcOptionsListsDelete = (459 | xlCommand);
// Excel命令, 删除选项列表
// XlCall.Excel(XlCall.xlcOptionsListsDelete, listName);

public static readonly int xlcSeriesAxes = (460 | xlCommand);
// Excel命令, 系列坐标轴
// XlCall.Excel(XlCall.xlcSeriesAxes, axisGroup);

public static readonly int xlcSeriesX = (461 | xlCommand);
// Excel命令, X系列
// XlCall.Excel(XlCall.xlcSeriesX, values);

public static readonly int xlcSeriesY = (462 | xlCommand);
// Excel命令, Y系列
// XlCall.Excel(XlCall.xlcSeriesY, values);

public static readonly int xlcErrorbarX = (463 | xlCommand);
// Excel命令, X误差线
// XlCall.Excel(XlCall.xlcErrorbarX, type, amount, minusValues);

public static readonly int xlcErrorbarY = (464 | xlCommand);
// Excel命令, Y误差线
// XlCall.Excel(XlCall.xlcErrorbarY, type, amount, minusValues);

public static readonly int xlcFormatChart = (465 | xlCommand);
// Excel命令, 设置图表格式
// XlCall.Excel(XlCall.xlcFormatChart);

public static readonly int xlcSeriesOrder = (466 | xlCommand);
// Excel命令, 系列顺序
// XlCall.Excel(XlCall.xlcSeriesOrder, series, order);

public static readonly int xlcMailLogoff = (467 | xlCommand);
// Excel命令, 邮件注销
// XlCall.Excel(XlCall.xlcMailLogoff);

public static readonly int xlcClearRoutingSlip = (468 | xlCommand);
// Excel命令, 清除传递名单
// XlCall.Excel(XlCall.xlcClearRoutingSlip);

public static readonly int xlcAppActivateMicrosoft = (469 | xlCommand);
// Excel命令, 激活Microsoft应用程序
// XlCall.Excel(XlCall.xlcAppActivateMicrosoft, application, wait);

public static readonly int xlcMailEditMailer = (470 | xlCommand);
// Excel命令, 编辑邮件程序
// XlCall.Excel(XlCall.xlcMailEditMailer);

public static readonly int xlcOnSheet = (471 | xlCommand);
// Excel命令, 工作表事件处理
// XlCall.Excel(XlCall.xlcOnSheet, macroText);

public static readonly int xlcStandardWidth = (472 | xlCommand);
// Excel命令, 标准列宽
// XlCall.Excel(XlCall.xlcStandardWidth, width);

public static readonly int xlcScenarioMerge = (473 | xlCommand);
// Excel命令, 合并方案
// XlCall.Excel(XlCall.xlcScenarioMerge, source);

public static readonly int xlcSummaryInfo = (474 | xlCommand);
// Excel命令, 摘要信息
// XlCall.Excel(XlCall.xlcSummaryInfo, title, subject, author, keywords, comments, template, lastSavedBy, revisionNumber, editTime, lastPrinted, createTime, lastSaveTime, numPages, numWords, numChars, security);

public static readonly int xlcFindFile = (475 | xlCommand);
// Excel命令, 查找文件
// XlCall.Excel(XlCall.xlcFindFile);

public static readonly int xlcActiveCellFont = (476 | xlCommand);
// Excel命令, 活动单元格字体
// XlCall.Excel(XlCall.xlcActiveCellFont, nameText, sizeNum, bold, italic, underline, strike, color, outline, shadow);

public static readonly int xlcEnableTipwizard = (477 | xlCommand);
// Excel命令, 启用提示向导
// XlCall.Excel(XlCall.xlcEnableTipwizard, enable);

public static readonly int xlcVbaMakeAddin = (478 | xlCommand);
// Excel命令, VBA制作加载项
// XlCall.Excel(XlCall.xlcVbaMakeAddin, fileName);

public static readonly int xlcInsertdatatable = (480 | xlCommand);
// Excel命令, 插入数据表
// XlCall.Excel(XlCall.xlcInsertdatatable, rowInput, colInput);

public static readonly int xlcWorkgroupOptions = (481 | xlCommand);
// Excel命令, 工作组选项
// XlCall.Excel(XlCall.xlcWorkgroupOptions, array);

public static readonly int xlcMailSendMailer = (482 | xlCommand);
// Excel命令, 发送邮件程序
// XlCall.Excel(XlCall.xlcMailSendMailer, to, subject);

public static readonly int xlcAutocorrect = (485 | xlCommand);
// Excel命令, 自动更正
// XlCall.Excel(XlCall.xlcAutocorrect, replaceText, withText, type);

public static readonly int xlcPostDocument = (489 | xlCommand);
// Excel命令, 发布文档
// XlCall.Excel(XlCall.xlcPostDocument, fileName);

public static readonly int xlcPicklist = (491 | xlCommand);
// Excel命令, 选择列表
// XlCall.Excel(XlCall.xlcPicklist);

public static readonly int xlcViewShow = (493 | xlCommand);
// Excel命令, 显示视图
// XlCall.Excel(XlCall.xlcViewShow, viewName);

public static readonly int xlcViewDefine = (494 | xlCommand);
// Excel命令, 定义视图
// XlCall.Excel(XlCall.xlcViewDefine, viewName, printSettings, rowColSettings);

public static readonly int xlcViewDelete = (495 | xlCommand);
// Excel命令, 删除视图
// XlCall.Excel(XlCall.xlcViewDelete, viewName);

public static readonly int xlcSheetBackground = (509 | xlCommand);
// Excel命令, 工作表背景
// XlCall.Excel(XlCall.xlcSheetBackground, fileName);

public static readonly int xlcInsertMapObject = (510 | xlCommand);
// Excel命令, 插入地图对象
// XlCall.Excel(XlCall.xlcInsertMapObject);

public static readonly int xlcOptionsMenono = (511 | xlCommand);
// Excel命令, 选项菜单
// XlCall.Excel(XlCall.xlcOptionsMenono);

public static readonly int xlcNormal = (518 | xlCommand);
// Excel命令, 普通视图
// XlCall.Excel(XlCall.xlcNormal);

public static readonly int xlcLayout = (519 | xlCommand);
// Excel命令, 布局
// XlCall.Excel(XlCall.xlcLayout);

public static readonly int xlcRmPrintArea = (520 | xlCommand);
// Excel命令, 删除打印区域
// XlCall.Excel(XlCall.xlcRmPrintArea);

public static readonly int xlcClearPrintArea = (521 | xlCommand);
// Excel命令, 清除打印区域
// XlCall.Excel(XlCall.xlcClearPrintArea);

public static readonly int xlcAddPrintArea = (522 | xlCommand);
// Excel命令, 添加打印区域
// XlCall.Excel(XlCall.xlcAddPrintArea);

public static readonly int xlcMoveBrk = (523 | xlCommand);
// Excel命令, 移动分页符
// XlCall.Excel(XlCall.xlcMoveBrk, breakType, location);

public static readonly int xlcHidecurrNote = (545 | xlCommand);
// Excel命令, 隐藏当前批注
// XlCall.Excel(XlCall.xlcHidecurrNote);

public static readonly int xlcHideallNotes = (546 | xlCommand);
// Excel命令, 隐藏所有批注
// XlCall.Excel(XlCall.xlcHideallNotes);

public static readonly int xlcDeleteNote = (547 | xlCommand);
// Excel命令, 删除批注
// XlCall.Excel(XlCall.xlcDeleteNote);

public static readonly int xlcTraverseNotes = (548 | xlCommand);
// Excel命令, 遍历批注
// XlCall.Excel(XlCall.xlcTraverseNotes);

public static readonly int xlcActivateNotes = (549 | xlCommand);
// Excel命令, 激活批注
// XlCall.Excel(XlCall.xlcActivateNotes);

public static readonly int xlcProtectRevisions = (620 | xlCommand);
// Excel命令, 保护修订
// XlCall.Excel(XlCall.xlcProtectRevisions, password);

public static readonly int xlcUnprotectRevisions = (621 | xlCommand);
// Excel命令, 取消保护修订
// XlCall.Excel(XlCall.xlcUnprotectRevisions, password);

public static readonly int xlcOptionsMe = (647 | xlCommand);
// Excel命令, 我的选项
// XlCall.Excel(XlCall.xlcOptionsMe);

public static readonly int xlcWebPublish = (653 | xlCommand);
// Excel命令, Web发布
// XlCall.Excel(XlCall.xlcWebPublish, fileName, item);

public static readonly int xlcNewwebquery = (667 | xlCommand);
// Excel命令, 新建Web查询
// XlCall.Excel(XlCall.xlcNewwebquery, url);

public static readonly int xlcPivotTableChart = (673 | xlCommand);
// Excel命令, 数据透视表图表
// XlCall.Excel(XlCall.xlcPivotTableChart);

public static readonly int xlcOptionsSave = (753 | xlCommand);
// Excel命令, 保存选项
// XlCall.Excel(XlCall.xlcOptionsSave, createBackup, readOnlyRecommended, saveExternalLinkValues, writeReservationPassword);

public static readonly int xlcOptionsSpell = (755 | xlCommand);
// Excel命令, 拼写选项
// XlCall.Excel(XlCall.xlcOptionsSpell, alwaysSuggest, ignoreUppercase, ignoreMixedDigits, dictionaryLanguage);

public static readonly int xlcHideallInkannots = (808 | xlCommand);
// Excel命令, 隐藏所有墨迹批注
// XlCall.Excel(XlCall.xlcHideallInkannots);