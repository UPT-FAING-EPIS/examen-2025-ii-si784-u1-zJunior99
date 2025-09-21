variable "aws_region" {
  description = "La región de AWS donde se desplegará la infraestructura."
  type        = string
  default     = "us-east-1"
}

variable "db_username" {
  description = "Nombre de usuario para la base de datos."
  type        = string
}

variable "db_password" {
  description = "Contraseña para la base de datos."
  type        = string
  sensitive   = true
}

variable "db_name" {
  description = "Nombre de la base de datos."
  type        = string
  default     = "apuestas_deportivas"
}

variable "instance_type" {
  description = "Tipo de instancia EC2 para el backend."
  type        = string
  default     = "t2.micro"
}

variable "vpc_cidr" {
  description = "CIDR para la VPC."
  type        = string
  default     = "10.0.0.0/16"
}

variable "public_subnet_cidr" {
  description = "CIDR para la subred pública."
  type        = string
  default     = "10.0.1.0/24"
}

variable "private_subnet_cidr" {
  description = "CIDR para la subred privada."
  type        = string
  default     = "10.0.2.0/24"
}

variable "location" {
  description = "Ubicación de los recursos en Azure"
  default     = "East US"
}