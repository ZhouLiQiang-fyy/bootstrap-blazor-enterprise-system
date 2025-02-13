/*
 Navicat Premium Data Transfer

 Source Server         : 10.10.1.105
 Source Server Type    : MySQL
 Source Server Version : 80400 (8.4.0)
 Source Host           : 10.10.1.105:3306
 Source Schema         : seat

 Target Server Type    : MySQL
 Target Server Version : 80400 (8.4.0)
 File Encoding         : 65001

 Date: 13/02/2025 15:00:40
*/

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for s_enum_list
-- ----------------------------
DROP TABLE IF EXISTS `s_enum_list`;
CREATE TABLE `s_enum_list`  (
  `table_name` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT '表名',
  `column_name` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT '字段名',
  `keys` tinyint NOT NULL COMMENT '键',
  `values` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT '值',
  `values_en_US` varchar(200) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT '(英文版)值'
) ENGINE = InnoDB AUTO_INCREMENT = 39 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci COMMENT = '系统枚举表' ROW_FORMAT = DYNAMIC;

-- ----------------------------
-- Records of s_enum_list
-- ----------------------------

-- ----------------------------
-- Table structure for s_sys_config
-- ----------------------------
DROP TABLE IF EXISTS `s_sys_config`;
CREATE TABLE `s_sys_config`  (
  `ID` int NOT NULL,
  `ValStr` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL DEFAULT NULL COMMENT '值',
  `Description` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL DEFAULT NULL COMMENT '说明',
  PRIMARY KEY (`ID`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci COMMENT = '系统配置表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of s_sys_config
-- ----------------------------
INSERT INTO `s_sys_config` VALUES (1, '0.000000.000', '当前系统版本号');
INSERT INTO `s_sys_config` VALUES (2, '1', '版本序号值');

-- ----------------------------
-- Table structure for zud_isolation
-- ----------------------------
DROP TABLE IF EXISTS `zud_isolation`;
CREATE TABLE `zud_isolation`  (
  `ID_UserME` char(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL DEFAULT NULL,
  `ID_User` char(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL DEFAULT NULL,
  `MkDate` datetime NULL DEFAULT CURRENT_TIMESTAMP,
  INDEX `ID_UserME`(`ID_UserME` ASC) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of zud_isolation
-- ----------------------------

SET FOREIGN_KEY_CHECKS = 1;
