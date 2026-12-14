#!/usr/bin/env python3
"""Reserve the managed gateway's stable address on the existing Docker network."""
import ipaddress
import json
import subprocess
import sys

NETWORK = "yeshua-net"
GATEWAY = "yeshua-nginx"
PRIVATE_NETWORKS = [ipaddress.ip_network(value) for value in
                    ("10.0.0.0/8", "172.16.0.0/12", "192.168.0.0/16")]


def docker(*arguments):
    return subprocess.check_output(["docker", *arguments], text=True, stderr=subprocess.PIPE)


def gateway_address(network):
    if network.get("Name") != NETWORK or network.get("Driver") != "bridge":
        raise ValueError("O gateway exige a rede bridge yeshua-net existente.")
    configurations = [item for item in network.get("IPAM", {}).get("Config", [])
                      if ":" not in item.get("Subnet", "") and item.get("Subnet")]
    if len(configurations) != 1:
        raise ValueError("A rede yeshua-net exige uma unica sub-rede IPv4 explicita.")
    configuration = configurations[0]
    subnet = ipaddress.ip_network(configuration["Subnet"], strict=True)
    if subnet.prefixlen > 30 or not any(subnet.subnet_of(private) for private in PRIVATE_NETWORKS):
        raise ValueError("A sub-rede do gateway deve ser IPv4 privada e possuir enderecos utilizaveis.")
    reserved = {ipaddress.ip_address(value) for value in
                (configuration.get("AuxiliaryAddresses") or {}).values()}
    if configuration.get("Gateway"):
        reserved.add(ipaddress.ip_address(configuration["Gateway"]))
    address = subnet.broadcast_address - 1
    while address in reserved and address > subnet.network_address:
        address -= 1
    if address <= subnet.network_address:
        raise ValueError("Nao ha endereco reservado disponivel para o gateway.")
    for container in (network.get("Containers") or {}).values():
        current = container.get("IPv4Address", "").split("/", 1)[0]
        if current == str(address) and container.get("Name") != GATEWAY:
            raise ValueError("O endereco reservado do gateway esta ocupado por outro container.")
    return str(address)


def prepare_network():
    try:
        inspected = docker("network", "inspect", NETWORK)
    except subprocess.CalledProcessError:
        # Do not treat a daemon/permission error as an absent network.
        names = docker("network", "ls", "--format", "{{.Name}}").splitlines()
        if NETWORK in names:
            raise ValueError("Nao foi possivel inspecionar a rede existente do gateway.")
        docker("network", "create", "--driver", "bridge", NETWORK)
        inspected = docker("network", "inspect", NETWORK)
    networks = json.loads(inspected)
    if len(networks) != 1:
        raise ValueError("A rede do gateway nao foi identificada de forma unica.")
    return gateway_address(networks[0])


if __name__ == "__main__":
    try:
        print(prepare_network())
    except (ValueError, KeyError, TypeError, OSError, subprocess.SubprocessError):
        print("Nao foi possivel reservar o endereco do gateway na rede yeshua-net; confira a rede e conflitos de IP.", file=sys.stderr)
        sys.exit(1)
