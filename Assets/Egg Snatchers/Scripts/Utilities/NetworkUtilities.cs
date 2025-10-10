using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using UnityEngine;

public static class NetworkUtilities {
    /// <summary>
    /// 获取本机的IPv4地址
    /// </summary>
    /// <param name="preferredSubnet">（可选，默认"192.168."）：优先返回的子网前缀</param>
    /// <returns>优先返回匹配 preferredSubnet 前缀的IP；如果没找到匹配的，返回第一个IPv4地址</returns>
    public static string GetLocalIPv4(string preferredSubnet = "192.168.") {
        // 通过 Dns.GetHostName() 获取主机名；通过 Dns.GetHostEntry() 获取主机的所有IP地址
        var host = Dns.GetHostEntry(Dns.GetHostName());
        // 遍历所有IP地址，筛选IPv4地址（InterNetwork类型）
        foreach (var ip in host.AddressList) {
            if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork) {
                if (ip.ToString().StartsWith(preferredSubnet)) {
                    return ip.ToString();
                }
            }
        }

        return host.AddressList
            .FirstOrDefault(ip => ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
            ?.ToString();
    }

    /// <summary>
    /// 根据指定的IP地址获取对应的子网掩码
    /// </summary>
    /// <param name="ipAddress">需要查询子网掩码的IP地址字符串</param>
    /// <returns>返回该地址对应的IPv4子网掩码</returns>
    /// <exception cref="Exception">如果未找到匹配的IP，抛出异常</exception>
    public static string GetSubnetMask(string ipAddress) {
        // 获取所有网络接口（网卡）
        foreach (var networkInterface in NetworkInterface.GetAllNetworkInterfaces()) {
            // 遍历每个接口的所有单播IP地址
            foreach (var unicastIPAddressInformation in networkInterface.GetIPProperties().UnicastAddresses) {
                // 找到与输入IP匹配的地址信息
                if (unicastIPAddressInformation.Address.ToString() == ipAddress) {
                    return unicastIPAddressInformation.IPv4Mask.ToString();
                }
            }
        }
        throw new Exception("Subnet Mask Not Found!");
    }

    /// <summary>
    /// 根据IP地址和子网掩码计算完整的IP范围
    /// </summary>
    /// <param name="ipAddress">起始IP地址</param>
    /// <param name="subnetMask">子网掩码</param>
    public static List<string> GetIPRange(string ipAddress, string subnetMask) {
        // ChatGPT Code
        List<string> ipRange = new List<string>();

        // 将IP地址和子网掩码转换为字节数组（每个数组4个字节）
        byte[] ipBytes = IPAddress.Parse(ipAddress).GetAddressBytes();
        byte[] maskBytes = IPAddress.Parse(subnetMask).GetAddressBytes();

        byte[] startIP = new byte[4];
        byte[] endIP = new byte[4];

        for (int i = 0; i < 4; i++) {
            // 计算网络起始IP：通过按位与（&）运算，将IP与掩码相与
            startIP[i] = (byte)(ipBytes[i] & maskBytes[i]);
            // 计算网络结束IP：通过按位或（|）运算，将IP与掩码的反码相或
            endIP[i] = (byte)(ipBytes[i] | ~maskBytes[i]);
        }

        // 将字节数组转换为32位无符号整数进行递增，遍历从起始到结束的所有整数值
        for (uint i = BitConverter.ToUInt32(startIP.Reverse().ToArray(), 0); i <= BitConverter.ToUInt32(endIP.Reverse().ToArray(), 0); i++) {
            // 将每个整数转换回IP地址字符串并添加到列表
            ipRange.Add(new IPAddress(BitConverter.GetBytes(i).Reverse().ToArray()).ToString());
        }

        return ipRange;
    }

    /// <summary>
    /// 简化版本的IP范围计算（假设标准C类网络）
    /// </summary>
    /// <param name="ipAddress">任意IP地址</param>
    public static List<string> GetIPRange(string ipAddress) {
        // Hard Coded Method if I can say so
        List<string> ipRange = new List<string>();

        string[] bytes = ipAddress.Split('.');

        string prefix = bytes[0] + '.' + bytes[1] + '.' + bytes[2] + '.';

        // We know that the max byte value is 255
        for (int i = 0; i <= 255; i++)
            ipRange.Add(prefix + i);

        // 返回256个IP地址
        return ipRange;
    }
}
