locals {
  suffix = "${var.env}-${var.location_short}"

  tags = {
    env      = var.env
    workload = var.workload
  }
}
