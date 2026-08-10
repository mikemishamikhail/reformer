<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
    <xsl:output method="xml" indent="yes" encoding="UTF-8"/>

    <xsl:key name="employees-key" match="item" use="concat(@name, '|', @surname)" />

    <xsl:template match="/Pay">
        <Employees>
            <xsl:for-each select="//item[generate-id() = generate-id(key('employees-key', concat(@name, '|', @surname)))]">
                <xsl:variable name="current-group" select="key('employees-key', concat(@name, '|', @surname))"/>
                <Employee name="{@name}" surname="{@surname}">
                    <xsl:for-each select="$current-group">
                        <salary amount="{@amount}">
                            <xsl:attribute name="mount">
                                <xsl:choose>
                                    <xsl:when test="local-name(..) != 'Pay'">
                                        <xsl:value-of select="local-name(..)"/>
                                    </xsl:when>
                                    <xsl:otherwise>
                                        <xsl:value-of select="@mount"/>
                                    </xsl:otherwise>
                                </xsl:choose>
                            </xsl:attribute>
                        </salary>
                    </xsl:for-each>
                </Employee>
            </xsl:for-each>
        </Employees>
    </xsl:template>
</xsl:stylesheet>